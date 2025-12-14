import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

import { Component, HostListener, OnInit, signal, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { DialogModule } from 'primeng/dialog';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { LikeSyncService } from '../../services/like-sync.service';
import { ActivatedRoute } from '@angular/router';
import { CreatePost } from '../create-post/create-post';
import { FileUploadModule } from 'primeng/fileupload';
interface Post {
  id: number;
  userId: number;
  authorName: string;
  authorImage?: string;
  text: string;
  mediaUrl?: string;
  createdAt: string;
  likesCount: number;
  likedByCurrentUser: boolean;
}
@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [
    FormsModule,
    CommonModule,
    DialogModule,
    CardModule,
    ButtonModule,
    CreatePost,
    FileUploadModule,
  ],
  templateUrl: './profile.html',
  styleUrl: './profile.scss',
})
export class Profile implements OnInit {
  imageVersion = Date.now();
  showDeleteDialog = false;
  postIdToDelete: number | null = null;
  editPostImage: File | null = null;
  editImagePreview: string | null = null;
  editPostDialog = false;
  editPostText = '';
  editPostId: number | null = null;
  isProfileOwner = false;

  profile: any;
  posts = signal<any[]>([]);
  postsCount = 0;
  currentPage = 1;
  pageSize = 10;
  loading = false;
  hasMore = true;
  currentProfileId = 0;

  private apiBase = 'https://localhost:7218/api';

  likesDialog = false;
  likesList: any[] = [];

  constructor(
    private http: HttpClient,
    private auth: AuthService,
    private likeSync: LikeSyncService,
    private route: ActivatedRoute
  ) {}

  ngOnInit() {
    this.route.paramMap.subscribe((params) => {
      const profileId = +params.get('id')!;
      this.initialize(profileId);
    });

    this.likeSync.likeChanged$.subscribe((update) => {
      if (!update) return;

      this.posts.update((posts) =>
        posts.map((p) => {
          if (p.id === update.postId) {
            if (update.liked && !p.likedByCurrentUser) {
              p.likesCount++;
              p.likedByCurrentUser = true;
            } else if (!update.liked && p.likedByCurrentUser) {
              p.likesCount--;
              p.likedByCurrentUser = false;
            }
          }
          return p;
        })
      );
    });
  }

  initialize(profileId: number) {
    const loggedUserId = this.auth.getUserIdFromToken();
    this.isProfileOwner = loggedUserId === profileId;
    this.currentProfileId = profileId;
    this.currentPage = 1;
    this.hasMore = true;
    this.posts.set([]);
    this.loadProfile(profileId);
  }

  openDeleteDialog(postId: number) {
    this.postIdToDelete = postId;
    this.showDeleteDialog = true;
  }

  confirmDelete() {
    if (!this.postIdToDelete) return;

    this.http.delete(`${this.apiBase}/posts/${this.postIdToDelete}`).subscribe({
      next: () => {
        this.posts.update((prev) => prev.filter((p) => p.id !== this.postIdToDelete));

        this.postsCount = this.posts().length;

        const userId = this.auth.getUserIdFromToken();
        this.loadProfile(userId);

        this.showDeleteDialog = false;
        this.postIdToDelete = null;
      },
    });
  }

  refreshFeed() {
    const userId = this.auth.getUserIdFromToken();
    this.currentPage = 1;
    this.hasMore = true;
    this.posts.set([]);
    this.loadProfile(userId);
  }

  handlePostCreated() {
    this.refreshFeed();
  }

  loadProfile(id: number, page: number = 1) {
    if (this.loading || !this.hasMore) return;

    this.loading = true;
    this.currentPage = page;

    this.http
      .get<any>(`${this.apiBase}/users/${id}`, {
        params: {
          page: page,
          pageSize: this.pageSize,
        },
      })
      .subscribe({
        next: (res) => {
          const newPosts = res.posts || [];

          if (page === 1) {
            this.profile = res;
            this.posts.set(newPosts);
          } else {
            this.posts.update((prev) => [...prev, ...newPosts]);
          }

          this.postsCount = this.posts().length;
          this.hasMore = newPosts.length === this.pageSize;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        },
      });
  }

  @HostListener('window:scroll', [])
  onScroll() {
    const scrollPosition = window.innerHeight + window.scrollY;
    const documentHeight = document.documentElement.scrollHeight;

    if (scrollPosition >= documentHeight - 100 && !this.loading && this.hasMore) {
      this.loadProfile(this.currentProfileId, this.currentPage + 1);
    }
  }

  hasPosts() {
    return this.posts().length > 0;
  }

  noPosts() {
    return this.posts().length === 0;
  }

  uploadProfileImage(event: any) {
    const file = event.target.files[0];
    if (!file) return;

    const form = new FormData();
    form.append('Image', file);

    this.http
      .post<{ imageUrl: string }>(`${this.apiBase}/users/upload-profile-image`, form)
      .subscribe({
        next: (res) => {
          this.profile.profileImageUrl = res.imageUrl;
          this.imageVersion = Date.now();
        },
      });
  }

  uploadCoverImage(event: any) {
    const file = event.target.files[0];
    if (!file) return;

    const form = new FormData();
    form.append('Image', file);

    this.http
      .post<{ imageUrl: string }>(`${this.apiBase}/users/upload-cover-image`, form)
      .subscribe({
        next: (res) => {
          this.profile.coverImageUrl = res.imageUrl;
          this.imageVersion = Date.now(); // 🔥
        },
      });
  }

  onEditImageSelect(event: any) {
    const file = event.files?.[0];
    if (!file) return;

    this.editPostImage = file;

    const reader = new FileReader();
    reader.onload = (e: any) => {
      this.editImagePreview = e.target.result;
    };
    reader.readAsDataURL(file);
  }

  clearEditImage() {
    this.editPostImage = null;
    this.editImagePreview = null;
  }

  closeEditPost() {
    this.editPostDialog = false;
    this.editPostId = null;
    this.editPostText = '';
    this.clearEditImage();
  }

  toggleLike(post: any) {
    const url = `${this.apiBase}/posts/${post.id}/like`;

    if (post.likedByCurrentUser) {
      this.http.delete(url).subscribe(() => {
        this.likeSync.broadcastLike(post.id, false);
      });
    } else {
      this.http.post(url, {}).subscribe(() => {
        this.likeSync.broadcastLike(post.id, true);
      });
    }
  }

  showLikes(postId: number) {
    this.http.get<any[]>(`${this.apiBase}/posts/${postId}/likes`).subscribe({
      next: (res) => {
        this.likesList = res;
        this.likesDialog = true;
      },
    });
  }

  openEditPost(post: any) {
    this.editPostId = post.id;
    this.editPostText = post.text;
    this.editImagePreview = post.mediaUrl || null;
    this.editPostImage = null;
    this.editPostDialog = true;
  }

  savePostEdit() {
    if (!this.editPostId) return;

    const form = new FormData();
    form.append('text', this.editPostText);

    if (this.editPostImage) {
      form.append('media', this.editPostImage);
    }

    this.http.put(`${this.apiBase}/posts/${this.editPostId}`, form).subscribe({
      next: () => {
        this.posts.update((posts) =>
          posts.map((p) => {
            if (p.id === this.editPostId) {
              p.text = this.editPostText;
              if (this.editImagePreview) {
                p.mediaUrl = this.editImagePreview;
              }
            }
            return p;
          })
        );

        this.closeEditPost();
      },
    });
  }

  getAuthorImage(post: Post) {
    return post.authorImage ?? '';
  }
}
