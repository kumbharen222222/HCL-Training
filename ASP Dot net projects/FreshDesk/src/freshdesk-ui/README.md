# FreshDesk UI

Angular single-page app for the FreshDesk helpdesk. It includes customer signup and ticket
tracking, ticket conversations, staff ticket/contact management, and admin user management.

## Run locally

Start Contacts.Api, Tickets.Api, Auth.Api, and Gateway first. Then run:

```bash
npm install
npm start
```

Open [http://localhost:4200](http://localhost:4200). The Angular dev server forwards `/api`
requests to the gateway at `http://localhost:5080` using `proxy.conf.json`.

Seeded staff accounts:

- Admin: `admin@example.com` / `Admin123!`
- Agent: `agent@example.com` / `Agent123!`

Build the production app with `npm run build`.
