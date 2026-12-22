import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, errorText, Ticket, utc } from '../api.service';

@Component({
  selector: 'app-my-tickets',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <div class="title-row">
      <div>
        <p class="eyebrow">CUSTOMER PORTAL</p>
        <h2>My tickets</h2>
      </div>
      <button type="button" (click)="showForm.set(!showForm())">
        {{ showForm() ? 'Cancel' : '+ Raise a ticket' }}
      </button>
    </div>

    <p [class]="isError() ? 'error' : 'message'" role="status">{{ message() }}</p>

    @if (showForm()) {
      <form class="card narrow" (ngSubmit)="create()">
        <h3>New ticket</h3>
        <label>Subject <input name="subject" [(ngModel)]="form.subject" required /></label>
        <label>Description <textarea name="description" [(ngModel)]="form.description" rows="3"></textarea></label>
        <label>Priority
          <select name="priority" [(ngModel)]="form.priority">
            <option>Low</option><option>Medium</option><option>High</option><option>Urgent</option>
          </select>
        </label>
        <button type="submit" [disabled]="busy()">Send ticket</button>
      </form>
    }

    <div class="table-wrap">
      <table>
        <thead><tr><th>#</th><th>Subject</th><th>Status</th><th>Priority</th><th>Last update</th></tr></thead>
        <tbody>
          @for (ticket of tickets(); track ticket.id) {
            <tr>
              <td>{{ ticket.id }}</td>
              <td><a [routerLink]="['/tickets', ticket.id]">{{ ticket.subject }}</a></td>
              <td><span [class]="'badge ' + ticket.status">{{ ticket.status }}</span></td>
              <td>{{ ticket.priority }}</td>
              <td>{{ utc(ticket.updatedAt) | date: 'dd MMM, h:mm a' }}</td>
            </tr>
          } @empty {
            <tr><td class="empty" colspan="5">You have no tickets yet.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class MyTicketsPage {
  private readonly api = inject(ApiService);
  readonly utc = utc;
  readonly tickets = signal<Ticket[]>([]);
  readonly showForm = signal(false);
  readonly message = signal('');
  readonly isError = signal(false);
  readonly busy = signal(false);
  form = { subject: '', description: '', priority: 'Medium' };

  constructor() {
    this.load();
  }

  load(): void {
    this.api.getTickets().subscribe({
      next: (tickets) => this.tickets.set(tickets),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  create(): void {
    this.busy.set(true);
    this.api.createTicket(this.form).subscribe({
      next: (ticket) => {
        this.show(`Ticket #${ticket.id} sent. We will reply soon.`, false);
        this.form = { subject: '', description: '', priority: 'Medium' };
        this.showForm.set(false);
        this.load();
      },
      error: (error: unknown) => {
        this.show(errorText(error), true);
        this.busy.set(false);
      },
      complete: () => this.busy.set(false)
    });
  }

  private show(text: string, error: boolean): void {
    this.message.set(text);
    this.isError.set(error);
  }
}
