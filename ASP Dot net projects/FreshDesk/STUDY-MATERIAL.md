# FreshDesk Frontend and Backend Study Material

This guide maps the FreshDesk application to the concepts and code in this workspace. Follow the sections in order and trace each feature from the browser through the APIs to the database.

## Application architecture

```text
Angular UI (http://localhost:4200)
        │ /api requests via proxy.conf.json
        ▼
YARP Gateway (http://localhost:5080)
        ├── Auth.Api      (http://localhost:5003)
        ├── Tickets.Api   (http://localhost:5002)
        └── Contacts.Api  (http://localhost:5047)
                  │
                  ▼
          SQLite databases
```

The user signs in through `Auth.Api`. It returns a JWT that the Angular interceptor attaches to later requests. The gateway routes each `/api/...` request to its service, and each API enforces its own authorization rules.

## Frontend: Angular

### 1. Web and TypeScript foundations

Learn semantic HTML, forms, CSS layout and responsive styles, then TypeScript variables, interfaces, classes, and modules.

In this app, start with:

- Shared page frame and role-based navigation: [app.ts](src/freshdesk-ui/src/app/app.ts), [app.html](src/freshdesk-ui/src/app/app.html)
- Shared layout and responsive styles: [styles.css](src/freshdesk-ui/src/styles.css)

### 2. Components, templates, and signals

Angular components combine TypeScript behavior with an HTML template. Signals hold UI state; changing a signal updates the rendered view. Angular's `@if` and `@for` show conditional content and lists.

Read:

- [home.ts](src/freshdesk-ui/src/app/pages/home.ts)
- [my-tickets.ts](src/freshdesk-ui/src/app/pages/my-tickets.ts)
- [ticket-detail.ts](src/freshdesk-ui/src/app/pages/ticket-detail.ts)

### 3. Routing, forms, and role guards

Routes map URLs to pages. Template-driven forms use `FormsModule` and `[(ngModel)]`. A route guard improves navigation by redirecting users who are not signed in or have the wrong role. Backend authorization remains the actual security boundary.

Read:

- Route definitions: [app.routes.ts](src/freshdesk-ui/src/app/app.routes.ts)
- Role guard and role landing paths: [auth.guard.ts](src/freshdesk-ui/src/app/auth.guard.ts)
- Login and signup forms: [login.ts](src/freshdesk-ui/src/app/pages/login.ts), [signup.ts](src/freshdesk-ui/src/app/pages/signup.ts)

### 4. HTTP, services, and JWTs

`ApiService` centralizes HTTP calls and shared login state. The interceptor attaches the saved bearer token to API requests. API errors are converted into readable messages for the pages.

Read:

- API models, methods, session state, and error formatting: [api.service.ts](src/freshdesk-ui/src/app/api.service.ts)
- Authorization header interceptor: [auth.interceptor.ts](src/freshdesk-ui/src/app/auth.interceptor.ts)
- Dev-server proxy to the gateway: [proxy.conf.json](src/freshdesk-ui/proxy.conf.json)
- Angular providers for routing and HTTP: [app.config.ts](src/freshdesk-ui/src/app/app.config.ts)

Official resources:

- [Angular tutorial](https://angular.dev/tutorials/learn-angular)
- [Components](https://angular.dev/guide/components)
- [Signals](https://angular.dev/guide/signals)
- [Routing](https://angular.dev/guide/routing)
- [Forms](https://angular.dev/guide/forms)
- [Making HTTP requests](https://angular.dev/guide/http)

## Backend: ASP.NET Core

### 1. API startup, dependency injection, and routing

Each API's `Program.cs` configures services such as controllers, database contexts, authentication, and health checks. Controllers define routes and HTTP behavior; DTOs shape request and response data.

Read:

- Auth startup and JWT validation: [Auth.Api/Program.cs](src/Auth.Api/Program.cs)
- Contacts startup and database setup: [Contacts.Api/Program.cs](src/Contacts.Api/Program.cs)
- Tickets startup and HTTP client setup: [Tickets.Api/Program.cs](src/Tickets.Api/Program.cs)
- Auth request/response DTOs: [Dtos.cs](src/Auth.Api/Models/Dtos.cs)

### 2. Entity Framework Core and SQLite

`DbContext` classes expose tables through `DbSet<T>`. Controllers use async EF Core operations to query and persist data.

Read:

- [AuthDb.cs](src/Auth.Api/Data/AuthDb.cs)
- [ContactsDb.cs](src/Contacts.Api/Data/ContactsDb.cs)
- [TicketDb.cs](src/Tickets.Api/Data/TicketDb.cs)

### 3. Authentication and authorization

The auth service hashes passwords and issues signed JWTs. APIs validate each token and use its claims and roles to decide whether a request is allowed. UI guards are not a replacement for these checks.

Read:

- Login, signup, and staff-user endpoints: [AuthController.cs](src/Auth.Api/Controller/AuthController.cs)
- User and service token creation: [TokenService.cs](src/Auth.Api/Service/TokenService.cs)
- Role-protected ticket endpoints: [TicketController.cs](src/Tickets.Api/Controller/TicketController.cs)
- Role-protected contact endpoints: [ContactsController.cs](src/Contacts.Api/Controllers/ContactsController.cs)

### 4. Service-to-service HTTP and the gateway

Auth.Api calls Contacts.Api when a customer signs up. Tickets.Api calls Contacts.Api to resolve a contact while creating or updating a ticket. The gateway routes browser API traffic to the correct service.

Read:

- Auth-to-Contacts client: [ContactsClient.cs](src/Auth.Api/Clients/ContactsClient.cs)
- Tickets-to-Contacts client: [ContactClients.cs](src/Tickets.Api/Clients/ContactClients.cs)
- Gateway middleware: [Gateway/Program.cs](src/Gateway/Program.cs)
- Gateway routes and service addresses: [Gateway/appsettings.json](src/Gateway/appsettings.json)

Official resources:

- [ASP.NET Core Web APIs](https://learn.microsoft.com/aspnet/core/web-api/?view=aspnetcore-10.0)
- [Dependency injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0)
- [EF Core documentation](https://learn.microsoft.com/ef/core/)
- [ASP.NET Core authentication](https://learn.microsoft.com/aspnet/core/security/authentication/?view=aspnetcore-10.0)
- [ASP.NET Core HTTP requests](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0)
- [YARP reverse proxy](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp?view=aspnetcore-10.0)

## Suggested hands-on sequence

1. Trace login from `login.ts` through the proxy and gateway to Auth.Api. Find where the JWT is saved and where the interceptor adds it.
2. Create a customer account. Follow the signup request from Angular to Auth.Api and its contact-creation call to Contacts.Api.
3. Create a ticket as a customer. Follow its request into Tickets.Api and confirm the server takes the contact ID from the token.
4. Open the ticket and add a reply. Trace the reply model, controller action, and database save.
5. Sign in as an agent. Search and filter tickets, then update a ticket's status.
6. Sign in as an admin. Add or remove a staff user and compare the UI route guard with the API's role authorization.
7. Change a field in a model and trace the required updates through the frontend type, API model, request handling, and database.

## Run and build

Start Contacts.Api, Tickets.Api, Auth.Api, and Gateway, then run the frontend from `src/freshdesk-ui`:

```bash
npm start
```

Build the Angular application with `npm run build`. Build the .NET solution from the repository root with:

```bash
dotnet build FreshDesk.slnx
```
