import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, errorText } from '../api.service';

@Component({
  selector: 'app-signup',
  imports: [FormsModule, RouterLink],
  template: `
    <form class="card narrow auth-card" (ngSubmit)="signup()">
      <p class="eyebrow">GET SUPPORT</p>
      <h2>Create an account</h2>
      <label>Name <input name="name" [(ngModel)]="form.name" autocomplete="name" required /></label>
      <label>Email <input name="email" [(ngModel)]="form.email" type="email" autocomplete="email" required /></label>
      <label>Password (min. 6) <input name="password" [(ngModel)]="form.password" type="password" autocomplete="new-password" minlength="6" required /></label>
      <label>Phone <input name="phone" [(ngModel)]="form.phone" autocomplete="tel" /></label>
      <label>Company <input name="company" [(ngModel)]="form.company" autocomplete="organization" /></label>
      <button type="submit" [disabled]="busy()">Sign up</button>
      <p class="error" role="alert">{{ error() }}</p>
      <p>Already have an account? <a routerLink="/login">Login</a></p>
    </form>
  `
})
export class SignupPage {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);

  readonly form = { name: '', email: '', password: '', phone: '', company: '' };
  readonly error = signal('');
  readonly busy = signal(false);

  signup(): void {
    this.error.set('');
    this.busy.set(true);
    this.api.signup(this.form).subscribe({
      next: (response) => {
        this.api.saveLogin(response);
        void this.router.navigateByUrl('/my-tickets');
      },
      error: (error: unknown) => {
        this.error.set(errorText(error));
        this.busy.set(false);
      },
      complete: () => this.busy.set(false)
    });
  }
}
