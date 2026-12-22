import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, Contact, errorText } from '../api.service';

@Component({
  selector: 'app-agent-contacts',
  imports: [FormsModule],
  template: `
    <div class="title-row">
      <div>
        <p class="eyebrow">AGENT WORKSPACE</p>
        <h2>Contacts</h2>
      </div>
      <button type="button" (click)="edit(null)">+ New contact</button>
    </div>
    <p [class]="isError() ? 'error' : 'message'" role="status">{{ message() }}</p>
    <div class="toolbar">
      <input name="search" [(ngModel)]="search" (ngModelChange)="load()" placeholder="Search name, email or company…" />
    </div>

    @if (showForm()) {
      <form class="card narrow" (ngSubmit)="save()">
        <h3>{{ form.id ? 'Edit contact #' + form.id : 'New contact' }}</h3>
        <label>Name <input name="name" [(ngModel)]="form.name" required /></label>
        <label>Email <input name="email" [(ngModel)]="form.email" type="email" required /></label>
        <label>Phone <input name="phone" [(ngModel)]="form.phone" /></label>
        <label>Company <input name="company" [(ngModel)]="form.company" /></label>
        <div class="row">
          <button type="submit" [disabled]="busy()">Save</button>
          <button type="button" class="light" (click)="showForm.set(false)">Cancel</button>
        </div>
      </form>
    }

    <div class="table-wrap">
      <table>
        <thead><tr><th>#</th><th>Name</th><th>Email</th><th>Phone</th><th>Company</th><th></th></tr></thead>
        <tbody>
          @for (contact of contacts(); track contact.id) {
            <tr>
              <td>{{ contact.id }}</td>
              <td><b>{{ contact.name }}</b></td>
              <td>{{ contact.email }}</td>
              <td>{{ contact.phone || '—' }}</td>
              <td>{{ contact.company || '—' }}</td>
              <td class="actions">
                <button class="small" type="button" (click)="edit(contact)">Edit</button>
                @if (api.role() === 'Admin') {
                  <button class="small danger" type="button" (click)="remove(contact)">Delete</button>
                }
              </td>
            </tr>
          } @empty {
            <tr><td class="empty" colspan="6">No contacts found.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class AgentContactsPage {
  readonly api = inject(ApiService);
  readonly contacts = signal<Contact[]>([]);
  readonly showForm = signal(false);
  readonly message = signal('');
  readonly isError = signal(false);
  readonly busy = signal(false);
  search = '';
  form = this.empty();

  constructor() {
    this.load();
  }

  private empty(): Contact {
    return { id: 0, name: '', email: '', phone: '', company: '' };
  }

  load(): void {
    this.api.getContacts(this.search).subscribe({
      next: (contacts) => this.contacts.set(contacts),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  edit(contact: Contact | null): void {
    this.form = contact ? { ...contact } : this.empty();
    this.showForm.set(true);
  }

  save(): void {
    this.busy.set(true);
    const request = this.form.id
      ? this.api.updateContact(this.form)
      : this.api.createContact(this.form);
    request.subscribe({
      next: () => {
        this.show('Contact saved.', false);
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

  remove(contact: Contact): void {
    if (!confirm(`Delete ${contact.name}? Their old tickets keep the name copy.`)) {
      return;
    }
    this.api.deleteContact(contact.id).subscribe({
      next: () => {
        this.show('Contact deleted.', false);
        this.load();
      },
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  private show(text: string, error: boolean): void {
    this.message.set(text);
    this.isError.set(error);
  }
}
