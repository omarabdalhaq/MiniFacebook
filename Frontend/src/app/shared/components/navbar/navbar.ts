import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { Router, RouterLink, NavigationEnd } from '@angular/router';
import { ButtonModule } from 'primeng/button';
import { AuthService } from '../../../services/auth.service';
import { filter } from 'rxjs';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, CommonModule, ButtonModule],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss',
})
export class Navbar {
  @Output() createClicked = new EventEmitter<void>();
  @Output() logoutClicked = new EventEmitter<void>();

  currentUserId = 0;
  isOnProfilePage = false;

  constructor(private auth: AuthService, private router: Router) {
    this.currentUserId = this.auth.getUserIdFromToken();

    this.router.events
      .pipe(filter((event) => event instanceof NavigationEnd))
      .subscribe((event: any) => {
        this.isOnProfilePage = event.url.startsWith('/profile');
      });
  }

  goToFeed() {
    this.router.navigate(['/feed']).then(() => {
      window.scrollTo({ top: 0, behavior: 'smooth' });
    });
  }

  createPostClick() {
    this.createClicked.emit();
  }

  logoutClick() {
    this.logoutClicked.emit();
  }
}
