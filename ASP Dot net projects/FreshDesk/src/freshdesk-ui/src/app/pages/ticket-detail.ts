import { DatePipe } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, errorText, Reply, Ticket, utc } from '../api.service';
import { homeFor } from '../auth.guard';

@Component({
  selector: 'app-ticket-detail',
  imports: [DatePipe, FormsModule, RouterLink],
  template: `
    <a class="back-link" [routerLink]="back()">← Back to tickets</a>
    <p [class]="isError() ? 'error' : 'message'" role="status">{{ message() }}</p>

    @if (ticket(); as current) {
      <section class="card ticket-summary">
        <p class="eyebrow">TICKET #{{ current.id }}</p>
        <h2>{{ current.subject }}</h2>
        <p class="description">{{ current.description || 'No description provided.' }}</p>
        <p class="hint">
          From <b>{{ current.contactName }}</b> · opened
          {{ utc(current.createdAt) | date: 'dd MMM yyyy, h:mm a' }}
        </p>

        @if (api.isStaff()) {
          <div class="row">
            <label>Status
              <select name="status" [(ngModel)]="status">
                <option>Open</option><option>Pending</option><option>Resolved</option><option>Closed</option>
              </select>
            </label>
            <label>Priority
              <select name="priority" [(ngModel)]="priority">
                <option>Low</option><option>Medium</option><option>High</option><option>Urgent</option>
              </select>
            </label>
            <button type="button" (click)="save(current)" [disabled]="busy()">Save changes</button>
            @if (api.role() === 'Admin') {
              <button type="button" class="danger" (click)="remove(current)">Delete ticket</button>
            }
          </div>
        } @else {
          <p>
            Status: <span [class]="'badge ' + current.status">{{ current.status }}</span>
            · Priority: {{ current.priority }}
          </p>
        }
      </section>

      <h3 class="section-title">Conversation</h3>
      @for (reply of replies(); track reply.id) {
        <article class="reply" [class.staff]="reply.authorRole !== 'Customer'">
          <div class="reply-meta">
            <b>{{ reply.authorName }}</b>
            <span class="role">{{ reply.authorRole }}</span>
            <small>{{ utc(reply.createdAt) | date: 'dd MMM, h:mm a' }}</small>
          </div>
          <p>{{ reply.message }}</p>
        </article>
      } @empty {
        <p class="hint">No replies yet.</p>
      }

      <form class="card" (ngSubmit)="reply(current)">
        <label>Your reply
          <textarea name="text" [(ngModel)]="text" rows="3" required></textarea>
        </label>
        <button type="submit" [disabled]="busy()">Send reply</button>
      </form>
    } @else if (!isError()) {
      <p class="hint">Loading ticket…</p>
    }
  `
})
export class TicketDetailPage implements OnInit {
  readonly api = inject(ApiService);
  private readonly router = inject(Router);
  readonly utc = utc;
  readonly id = input.required<string>();
  readonly ticket = signal<Ticket | null>(null);
  readonly replies = signal<Reply[]>([]);
  readonly message = signal('');
  readonly isError = signal(false);
  readonly busy = signal(false);
  status = '';
  priority = '';
  text = '';

  ngOnInit(): void {
    this.load();
  }

  back(): string {
    return homeFor(this.api.role());
  }

  load(): void {
    const ticketId = Number(this.id());
    this.api.getTicket(ticketId).subscribe({
      next: (ticket) => {
        this.status = ticket.status;
        this.priority = ticket.priority;
        this.ticket.set(ticket);
      },
      error: (error: unknown) => this.show(errorText(error), true)
    });
    this.api.getReplies(ticketId).subscribe({
      next: (replies) => this.replies.set(replies),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  save(ticket: Ticket): void {
    this.busy.set(true);
    this.api.updateTicket({ ...ticket, status: this.status, priority: this.priority }).subscribe({
      next: () => {
        this.show('Ticket updated.', false);
        this.load();
      },
      error: (error: unknown) => {
        this.show(errorText(error), true);
        this.busy.set(false);
      },
      complete: () => this.busy.set(false)
    });
  }

  remove(ticket: Ticket): void {
    if (!confirm(`Delete ticket #${ticket.id}?`)) {
      return;
    }
    this.api.deleteTicket(ticket.id).subscribe({
      next: () => void this.router.navigateByUrl('/agent/tickets'),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  reply(ticket: Ticket): void {
    this.busy.set(true);
    this.api.addReply(ticket.id, this.text).subscribe({
      next: (reply) => {
        this.replies.update((items) => [...items, reply]);
        this.text = '';
        this.show('Reply sent.', false);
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
