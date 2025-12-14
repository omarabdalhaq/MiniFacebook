import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [FormsModule, RouterLink, CardModule, ButtonModule, InputTextModule, PasswordModule],
  templateUrl: './signup.html',
  styleUrl: './signup.scss',
})
export class Signup {
  email = '';
  userName = '';
  displayName = '';
  password = '';
  bio = '';
  errorMessage = '';

  constructor(private auth: AuthService, private router: Router) {}

  signup() {
    this.errorMessage = '';

    this.auth
      .signup({
        email: this.email,
        password: this.password,
        displayName: this.displayName,
        userName: this.userName,
        bio: this.bio,
      })
      .subscribe({
        next: () => this.router.navigate(['/feed']),
        error: (err) => {
          this.errorMessage = err?.error?.message ?? 'Signup failed';
        },
      });
  }
}
