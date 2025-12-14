import { Component, ViewChild } from '@angular/core';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { CreatePost } from './Pages/create-post/create-post';
import { Navbar } from './shared/components/navbar/navbar';
import { AuthService } from './services/auth.service';
import { CommonModule } from '@angular/common';
import { filter } from 'rxjs';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Navbar, CommonModule, CreatePost],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  @ViewChild(CreatePost) createPost!: CreatePost;
  showNavbar = true;

  constructor(private auth: AuthService, router: Router) {
    router.events
      .pipe(filter((event) => event instanceof NavigationEnd))
      .subscribe((route: any) => {
        const hideNavbarPages = ['/login', '/signup'];
        this.showNavbar = !hideNavbarPages.includes(route.urlAfterRedirects);
      });
  }

  openCreate() {
    if (this.createPost) this.createPost.open();
  }

  logout() {
    this.auth.logout();
  }

  handleCreated(formData: any) {
    const outlet = document.querySelector('router-outlet') as any;
    const activeComponent = outlet?.component;

    if (activeComponent && activeComponent.refreshFeed) {
      activeComponent.refreshFeed();
    }
  }
}
