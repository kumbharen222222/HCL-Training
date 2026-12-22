import { Routes } from '@angular/router';
import { roleGuard } from './auth.guard';
import { HomePage } from './pages/home';
import { LoginPage } from './pages/login';
import { SignupPage } from './pages/signup';
import { MyTicketsPage } from './pages/my-tickets';
import { TicketDetailPage } from './pages/ticket-detail';
import { AgentTicketsPage } from './pages/agent-tickets';
import { AgentContactsPage } from './pages/agent-contacts';
import { AdminUsersPage } from './pages/admin-users';

export const routes: Routes = [
  { path: '', component: HomePage },
  { path: 'login', component: LoginPage },
  { path: 'signup', component: SignupPage },
  { path: 'my-tickets', component: MyTicketsPage, canActivate: [roleGuard('Customer')] },
  {
    path: 'tickets/:id',
    component: TicketDetailPage,
    canActivate: [roleGuard('Customer', 'Agent', 'Admin')]
  },
  {
    path: 'agent/tickets',
    component: AgentTicketsPage,
    canActivate: [roleGuard('Agent', 'Admin')]
  },
  {
    path: 'agent/contacts',
    component: AgentContactsPage,
    canActivate: [roleGuard('Agent', 'Admin')]
  },
  { path: 'admin/users', component: AdminUsersPage, canActivate: [roleGuard('Admin')] },
  { path: '**', redirectTo: '' }
];
