import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, AppUser, errorText, utc } from '../api.service';

@Component({
  selector: 'app-admin-users',
  imports: [DatePipe, FormsModule],
  template: `
    <div class="title-row">
      <div>
        <p class="eyebrow">ADMINISTRATION</p>
        <h2>Users</h2>
      </div>
    </div>
    <p [class]="isError() ? 'error' : 'message'" role="status">{{ message() }}</p>

    <form class="card narrow" (ngSubmit)="create()">
      <h3>Add a staff user</h3>
      <label>Name <input name="name" [(ngModel)]="form.name" required /></label>
      <label>Email <input name="email" [(ngModel)]="form.email" type="email" required /></label>
      <label>Password (min. 6) <input name="password" [(ngModel)]="form.password" type="password" minlength="6" required /></label>
      <label>Role
        <select name="role" [(ngModel)]="form.role">
          <option>Agent</option><option>Admin</option>
        </select>
      </label>
      <button type="submit" [disabled]="busy()">Add user</button>
      <p class="hint">Customers are not added here: they sign up themselves.</p>
    </form>

    <div class="table-wrap">
      <table>
        <thead><tr><th>#</th><th>Name</th><th>Email</th><th>Role</th><th>Contact #</th><th>Since</th><th></th></tr></thead>
        <tbody>
          @for (user of users(); track user.id) {
            <tr>
              <td>{{ user.id }}</td>
              <td>{{ user.name }}</td>
              <td>{{ user.email }}</td>
              <td><span class="role">{{ user.role }}</span></td>
              <td>{{ user.contactId ?? '—' }}</td>
              <td>{{ utc(user.createdAt) | date: 'dd MMM yyyy' }}</td>
              <td><button class="small danger" type="button" (click)="remove(user)">Remove</button></td>
            </tr>
          } @empty {
            <tr><td class="empty" colspan="7">No users found.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class AdminUsersPage {
  private readonly api = inject(ApiService);
  readonly utc = utc;
  readonly users = signal<AppUser[]>([]);
  readonly message = signal('');
  readonly isError = signal(false);
  readonly busy = signal(false);
  form = { name: '', email: '', password: '', role: 'Agent' };

  constructor() {
    this.load();
  }

  load(): void {
    this.api.getUsers().subscribe({
      next: (users) => this.users.set(users),
      error: (error: unknown) => this.show(errorText(error), true)
    });
  }

  create(): void {
    this.busy.set(true);
    this.api.createUser(this.form).subscribe({
      next: (user) => {
        this.show(`${user.role} ${user.name} added.`, false);
        this.form = { name: '', email: '', password: '', role: 'Agent' };
        this.load();
      },
      error: (error: unknown) => {
        this.show(errorText(error), true);
        this.busy.set(false);
      },
      complete: () => this.busy.set(false)
    });
  }

  remove(user: AppUser): void {
    if (!confirm(`Remove ${user.name}? They can no longer log in.`)) {
      return;
    }
    this.api.deleteUser(user.id).subscribe({
      next: () => {
        this.show(`${user.name} removed.`, false);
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
