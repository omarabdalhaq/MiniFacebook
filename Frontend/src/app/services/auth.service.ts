import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, map, Observable, tap, throwError } from 'rxjs';

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  userId: number;
  userName: string;
  displayName: string;
  refreshToken: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface SignupRequest {
  userName: string;
  email: string;
  password: string;
  displayName: string;
  bio?: string;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private apiUrl = 'https://localhost:7218/api/auth';

  accessToken = signal<string | null>(null);
  currentUser = signal<{ id: number; userName: string; displayName: string } | null>(null);

  constructor(private http: HttpClient, private router: Router) {
    const token = localStorage.getItem('access_token');
    const userId = localStorage.getItem('user_id');
    const userName = localStorage.getItem('user_name');
    const displayName = localStorage.getItem('display_name');

    if (token && userId && userName && displayName) {
      this.accessToken.set(token);
      this.currentUser.set({
        id: +userId,
        userName,
        displayName,
      });
    }
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('access_token');
  }

  signup(data: SignupRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/signup`, data, {
        withCredentials: true,
      })
      .pipe(tap((res) => this.setSession(res)));
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.apiUrl}/login`, data, {
        withCredentials: true,
      })
      .pipe(tap((res) => this.setSession(res)));
  }

  refreshAccessToken(): Observable<string> {
    return this.http
      .post<AuthResponse>(
        `${this.apiUrl}/refresh`,
        {},
        {
          withCredentials: true,
        }
      )
      .pipe(
        tap((res) => this.setSession(res)),
        map((res) => res.accessToken),
        catchError((err) => {
          this.logout();
          return throwError(() => err);
        })
      );
  }

  logout(): void {
    this.http.post(`${this.apiUrl}/logout`, {}, { withCredentials: true }).subscribe({
      next: () => {},
      error: () => {},
    });

    this.accessToken.set(null);
    this.currentUser.set(null);
    localStorage.removeItem('access_token');
    localStorage.removeItem('user_id');
    localStorage.removeItem('user_name');
    localStorage.removeItem('display_name');

    this.router.navigate(['/login']);
  }

  private setSession(res: AuthResponse) {
    this.accessToken.set(res.accessToken);
    this.currentUser.set({
      id: res.userId,
      userName: res.userName,
      displayName: res.displayName,
    });

    localStorage.setItem('access_token', res.accessToken);
    localStorage.setItem('user_id', res.userId.toString());
    localStorage.setItem('user_name', res.userName);
    localStorage.setItem('display_name', res.displayName);
  }

  getUserIdFromToken(): number {
    const token = localStorage.getItem('access_token');
    if (!token) return 0;

    const payload = JSON.parse(atob(token.split('.')[1]));
    return payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']
      ? Number(payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'])
      : 0;
  }
}
