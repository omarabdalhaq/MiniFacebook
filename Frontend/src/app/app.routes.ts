import { Routes } from '@angular/router';
import { Login } from './Pages/login/login';
import { Signup } from './Pages/signup/signup';
import { Feed } from './Pages/feed/feed';
import { Profile } from './Pages/profile/profile';
import { authGuard } from './core/guards/auth.guard';
import { CreatePost } from './Pages/create-post/create-post';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: Login },
  { path: 'signup', component: Signup },

  { path: 'feed', component: Feed, canActivate: [authGuard] },
  { path: 'create', component: CreatePost, canActivate: [authGuard] },

  { path: 'profile/:id', component: Profile, canActivate: [authGuard] },

  { path: '**', redirectTo: 'login' },
];
