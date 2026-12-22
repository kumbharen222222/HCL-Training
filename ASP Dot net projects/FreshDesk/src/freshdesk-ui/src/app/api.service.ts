import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';

export interface LoginResponse {
  token: string;
  name: string;
  email: string;
  role: 'Customer' | 'Agent' | 'Admin';
  contactId: number | null;
}

export interface Ticket {
  id: number;
  subject: string;
  description: string | null;
  status: string;
  priority: string;
  contactId: number;
  contactName: string;
  createdAt: string;
  updatedAt: string;
}

export interface Reply {
  id: number;
  ticketId: number;
  authorName: string;
  authorRole: string;
  message: string;
  createdAt: string;
}

export interface Contact {
  id: number;
  name: string;
  email: string;
  phone: string | null;
  company: string | null;
}

export interface AppUser {
  id: number;
  name: string;
  email: string;
  role: string;
  contactId: number | null;
  createdAt: string;
}

export const utc = (value: string): string =>
  value.endsWith('Z') ? value : `${value}Z`;

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  readonly user = signal<LoginResponse | null>(
    JSON.parse(localStorage.getItem('user') ?? 'null') as LoginResponse | null
  );
  readonly role = computed(() => this.user()?.role ?? '');
  readonly isStaff = computed(() => this.role() === 'Agent' || this.role() === 'Admin');

  login(email: string, password: string) {
    return this.http.post<LoginResponse>('/api/auth/login', { email, password });
  }

  signup(data: { name: string; email: string; password: string; phone: string; company: string }) {
    return this.http.post<LoginResponse>('/api/auth/signup', data);
  }

  saveLogin(response: LoginResponse): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('user', JSON.stringify(response));
    this.user.set(response);
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.user.set(null);
  }

  getUsers() {
    return this.http.get<AppUser[]>('/api/auth/users');
  }

  createUser(user: { name: string; email: string; password: string; role: string }) {
    return this.http.post<AppUser>('/api/auth/users', user);
  }

  deleteUser(id: number) {
    return this.http.delete(`/api/auth/users/${id}`);
  }

  getTickets(search = '', status = '') {
    return this.http.get<Ticket[]>('/api/tickets', { params: { search, status } });
  }

  getTicket(id: number) {
    return this.http.get<Ticket>(`/api/tickets/${id}`);
  }

  createTicket(ticket: Partial<Ticket>) {
    return this.http.post<Ticket>('/api/tickets', ticket);
  }

  updateTicket(ticket: Ticket) {
    return this.http.put(`/api/tickets/${ticket.id}`, ticket);
  }

  deleteTicket(id: number) {
    return this.http.delete(`/api/tickets/${id}`);
  }

  getReplies(id: number) {
    return this.http.get<Reply[]>(`/api/tickets/${id}/replies`);
  }

  addReply(id: number, message: string) {
    return this.http.post<Reply>(`/api/tickets/${id}/replies`, { message });
  }

  getContacts(search = '') {
    return this.http.get<Contact[]>('/api/contacts', { params: { search } });
  }

  createContact(contact: Partial<Contact>) {
    return this.http.post<Contact>('/api/contacts', contact);
  }

  updateContact(contact: Contact) {
    return this.http.put(`/api/contacts/${contact.id}`, contact);
  }

  deleteContact(id: number) {
    return this.http.delete(`/api/contacts/${id}`);
  }
}

export function errorText(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Request failed.';
  }

  const body: unknown = error.error;
  const detail =
    typeof body === 'string'
      ? body
      : typeof body === 'object' && body !== null && 'title' in body
        ? String(body.title)
        : error.statusText || 'Request failed.';

  return `${error.status}: ${detail}`;
}
