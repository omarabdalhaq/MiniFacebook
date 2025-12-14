import { CommonModule, DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, HostListener, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { Dialog } from 'primeng/dialog';
import { LikeSyncService } from '../../services/like-sync.service';
import { Router, RouterLink } from '@angular/router';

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
  selector: 'app-feed',
  standalone: true,
  imports: [CardModule, DatePipe, ButtonModule, Dialog, CommonModule, FormsModule, RouterLink],
  templateUrl: './feed.html',
  styleUrl: './feed.scss',
})
export class Feed implements OnInit {
  currentPage = 1;
  pageSize = 10;
  posts = signal<Post[]>([]);
  private apiUrl = 'https://localhost:7218/api/posts';
  loading = false;
  hasMore = true;

  constructor(private http: HttpClient, private likeSync: LikeSyncService, private router: Router) {
    this.loadFeed();
  }

  ngOnInit() {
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

  loadFeed(page: number = 1) {
    if (this.loading || !this.hasMore) return;

    this.loading = true;
    this.currentPage = page;

    this.http
      .get<any>(`${this.apiUrl}/feed`, {
        params: {
          page: page,
          pageSize: this.pageSize,
        },
      })
      .subscribe({
        next: (res) => {
          const newPosts = res.items || [];

          if (page === 1) {
            this.posts.set(newPosts);
          } else {
            this.posts.update((prev) => [...prev, ...newPosts]);
          }

          this.hasMore = newPosts.length === this.pageSize;
          this.loading = false;
        },
        error: () => {
          this.loading = false;
        },
      });
  }

  refreshFeed() {
    this.currentPage = 1;
    this.hasMore = true;
    this.loadFeed(1);
  }

  @HostListener('window:scroll', [])
  onScroll() {
    const scrollPosition = window.innerHeight + window.scrollY;
    const documentHeight = document.documentElement.scrollHeight;

    if (scrollPosition >= documentHeight - 100 && !this.loading && this.hasMore) {
      this.loadFeed(this.currentPage + 1);
    }
  }

  getMediaUrl(post: Post) {
    return post.mediaUrl ?? '';
  }

  getAuthorImage(post: Post) {
    return post.authorImage ?? '';
  }

  hasNoPosts() {
    return this.posts().length === 0;
  }

  getAvatarLetter(post: Post) {
    return (post.authorName ?? '').charAt(0).toUpperCase();
  }

  openProfile(id: number) {
    this.router.navigate(['/profile', id]);
  }

  handleCreatePost(formData: FormData) {
    this.http.post<any>(`${this.apiUrl}`, formData).subscribe({
      next: (newPost) => {
        this.posts.update((prev) => [newPost, ...prev]);
      },
    });
  }

  toggleLike(post: Post) {
    if (post.likedByCurrentUser) {
      this.http.delete(`${this.apiUrl}/${post.id}/like`).subscribe(() => {
        this.likeSync.broadcastLike(post.id, false);
      });
    } else {
      this.http.post(`${this.apiUrl}/${post.id}/like`, {}).subscribe(() => {
        this.likeSync.broadcastLike(post.id, true);
      });
    }
  }

  likesDialog = false;
  likesList: any[] = [];

  showLikes(postId: number) {
    this.http.get<any[]>(`${this.apiUrl}/${postId}/likes`).subscribe({
      next: (res) => {
        this.likesList = res;
        this.likesDialog = true;
      },
    });
  }
}
