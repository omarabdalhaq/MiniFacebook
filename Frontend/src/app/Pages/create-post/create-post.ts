import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { FileUploadModule } from 'primeng/fileupload';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-create-post',
  standalone: true,
  imports: [DialogModule, FormsModule, ButtonModule, FileUploadModule, CommonModule],
  templateUrl: './create-post.html',
  styleUrl: './create-post.scss',
})
export class CreatePost {
  visible = false;
  text = '';
  selectedFile: File | null = null;
  previewUrl: string | null = null;

  @Output() submitPost = new EventEmitter<FormData>();

  private apiUrl = 'https://localhost:7218/api/posts';

  constructor(private http: HttpClient) {}

  open() {
    this.visible = true;
  }

  onFileSelect(event: any) {
    const file = event?.files?.[0];
    if (file) {
      this.selectedFile = file;
      const reader = new FileReader();
      reader.onload = (e: any) => (this.previewUrl = e.target.result);
      reader.readAsDataURL(file);
    }
  }

  publish() {
    const form = new FormData();
    form.append('Text', this.text);
    if (this.selectedFile) form.append('Media', this.selectedFile);

    this.http.post(this.apiUrl, form).subscribe({
      next: (res) => {
        this.submitPost.emit(form);
        this.visible = false;
        this.text = '';
        this.selectedFile = null;
        this.previewUrl = null;
      },
      error: (err) => console.error(err),
    });
  }
  clearImage() {
    this.selectedFile = null;
    this.previewUrl = null;
  }

  get isDisabled() {
    return this.text.trim().length === 0;
  }
}
