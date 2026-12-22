import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, errorText } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  template: `
    <form class="card narrow auth-card" (ngSubmit)="login()">
      <p class="eyebrow">WELCOME BACK</p>
      <h2>Login</h2>
      <label>Email <input name="email" [(ngModel)]="email" type="email" autocomplete="username" required /></label>
      <label>Password <input name="password" [(ngModel)]="password" type="password" autocomplete="current-password" required /></label>
      <button type="submit" [disabled]="busy()">Login</button>
      <p class="error" role="alert">{{ error() }}</p>
      <p>New customer? <a routerLink="/signup">Create an account</a></p>
      <p class="hint">Demo staff: admin&#64;example.com / Admin123! · agent&#64;example.com / Agent123!</p>
    </form>
  `
})
export class LoginPage {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);

  email = '';
  password = '';
  readonly error = signal('');
  readonly busy = signal(false);

  login(): void {
    this.error.set('');
    this.busy.set(true);
    this.api.login(this.email, this.password).subscribe({
      next: (response) => {
        this.api.saveLogin(response);
        void this.router.navigateByUrl(homeFor(response.role));
      },
      error: (error: unknown) => {
        this.error.set(errorText(error));
        this.busy.set(false);
      },
      complete: () => this.busy.set(false)
    });
  }
}
