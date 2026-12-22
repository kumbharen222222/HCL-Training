import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, Contact, errorText, Ticket, utc } from '../api.service';

@Component({
  selector: 'app-agent-tickets',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <div class="title-row">
      <div>
        <p class="eyebrow">AGENT WORKSPACE</p>
        <h2>All tickets</h2>
      </div>
      <button type="button" (click)="openForm()">+ New ticket</button>
    </div>
    <p [class]="isError() ? 'error' : 'message'" role="status">{{ message() }}</p>
    <div class="toolbar">
      <input name="search" [(ngModel)]="search" (ngModelChange)="load()" placeholder="Search subject, description or contact…" />
      <select name="status" [(ngModel)]="status" (ngModelChange)="load()">
        <option value="">All statuses</option>
        <option>Open</option><option>Pending</option><option>Resolved</option><option>Closed</option>
      </select>
    </div>

    @if (showForm()) {
      <form class="card narrow" (ngSubmit)="create()">
        <h3>New ticket for a contact</h3>
        <label>Contact
          <select name="contactId" [(ngModel)]="form.contactId" required>
            @for (contact of contacts(); track contact.id) {
              <option [ngValue]="contact.id">{{ contact.name }} ({{ contact.email }})</option>
            }
          </select>
        </label>
        <label>Subject <input name="subject" [(ngModel)]="form.subject" required /></label>
        <label>Description <textarea name="description" [(ngModel)]="form.description" rows="3"></textarea></label>
        <label>Priority
          <select name="priority" [(ngModel)]="form.priority">
            <option>Low</option><option>Medium</option><option>High</option><option>Urgent</option>
          </select>
        </label>
        <div class="row">
          <button type="submit" [disabled]="busy() || contacts().length === 0">Save ticket</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    <div class="table-wrap">
      <table>
        <thead><tr><th>#</th><th>Subject</th><th>Contact</th><th>Status</th><th>Priority</th><th>Updated</th></tr></thead>
        <tbody>
          @for (ticket of tickets(); track ticket.id) {
            <tr>
              <td>{{ ticket.id }}</td>
              <td><a [routerLink]="['/tickets', ticket.id]">{{ ticket.subject }}</a></td>
              <td>{{ ticket.contactName }}</td>
              <td><span [class]="'badge ' + ticket.status">{{ ticket.status }}</span></td>
              <td>{{ ticket.priority }}</td>
              <td>{{ utc(ticket.updatedAt) | date: 'dd MMM, h:mm a' }}</td>
            </tr>
          } @empty {
            <tr><td class="empty" colspan="6">No tickets found.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class AgentTicketsPage {
  private readonly api = inject(ApiService);
  readonly utc = utc;
  readonly tickets = signal<Ticket[]>([]);
  readonly contacts = signal<Contact[]>([]);
  readonly showForm = signal(false);
  readonly message = signal('');
  readonly isError = signal(false);
  readonly busy = signal(false);
  search = '';
  status = '';
  form = { contactId: 0, subject: '', description: '', priority: 'Medium' };

  constructor() {
    this.load();
  }

  load(): void {
    this.api.getTickets(this.search, this.status).subscribe({
      next: (tickets) => this.tickets.set(tickets),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  openForm(): void {
    this.api.getContacts().subscribe({
      next: (contacts) => {
        this.contacts.set(contacts);
        this.form = {
          contactId: contacts[0]?.id ?? 0,
          subject: '',
          description: '',
          priority: 'Medium'
        };
        this.showForm.set(true);
      },
      error: (error: unknown) => this.show(`Could not load contacts: ${errorText(error)}`, true)
    });
  }

  create(): void {
    this.busy.set(true);
    this.api.createTicket(this.form).subscribe({
      next: (ticket) => {
        this.show(`Ticket #${ticket.id} created.`, false);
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
