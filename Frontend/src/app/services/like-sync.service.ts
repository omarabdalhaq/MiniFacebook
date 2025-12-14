import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LikeSyncService {
  private likeChangeSource = new Subject<{ postId: number; liked: boolean }>();
  likeChanged$ = this.likeChangeSource.asObservable();

  broadcastLike(postId: number, liked: boolean) {
    this.likeChangeSource.next({ postId, liked });
  }
}
