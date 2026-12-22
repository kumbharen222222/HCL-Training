import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  template: `
    <section class="hero">
      <p class="eyebrow">CUSTOMER SUPPORT</p>
      <h1>How can we help you?</h1>
      <p>Raise a support ticket and our team will answer you here.</p>
      @if (api.user(); as user) {
        <a class="button big" [routerLink]="start(user.role)">
          Go to {{ user.role === 'Customer' ? 'my tickets' : 'the ticket desk' }}
        </a>
      } @else {
        <a class="button big" routerLink="/signup">Create an account</a>
        <a class="button big light" routerLink="/login">Login</a>
      }
    </section>

    <section class="cards" aria-label="How it works">
      <article class="card">
        <span class="step">01</span>
        <h3>Sign up</h3>
        <p>Make a free customer account with your email.</p>
      </article>
      <article class="card">
        <span class="step">02</span>
        <h3>Raise a ticket</h3>
        <p>Tell us the problem and get a ticket number.</p>
      </article>
      <article class="card">
        <span class="step">03</span>
        <h3>Talk to us</h3>
        <p>Our agents reply on the ticket until it is solved.</p>
      </article>
    </section>
  `
})
export class HomePage {
  readonly api = inject(ApiService);
  readonly start = homeFor;
}
