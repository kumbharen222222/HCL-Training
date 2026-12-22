// =====================================================================================
// FILE: wwwroot/app.js
// WHAT: All the JavaScript of the FreshDesk page. It loads, searches, creates,
//       updates and deletes tickets and contacts.
// WHY:  The page (index.html) only has empty tables and forms. This file fills them
//       with data from the server and sends the user's changes back.
//
// HOW THE PAGE TALKS TO THE SERVER (the big picture):
//
//   Button click in index.html
//      -> a function in this file (e.g. saveTicket)
//      -> api('POST', '/api/tickets', ...)          (our one helper for every call)
//      -> fetch() sends it to the GATEWAY           http://localhost:5080/api/tickets
//      -> Gateway (YARP, Gateway/appsettings.json) forwards it:
//             /api/tickets/**  -> Tickets.Api  :5082
//             /api/contacts/** -> Contacts.Api :5081
//      -> the controller method runs                 (TicketsController.Create)
//      -> it saves to its own database               (FreshDeskTicketsDb)
//      -> JSON comes back the same way -> we redraw the table
//
//   The page never uses 5081 or 5082. It only knows "/api/...", so it has no idea
//   there are two services. That is the job of the gateway.
//
// MAP: every function, who calls it, and where it ends up
//
//   Function              Called by (index.html)          Server call          Ends in (controller method)
//   --------------------  ------------------------------  -------------------  ----------------------------------
//   loadTickets()         page start, search box, filter  GET    /api/tickets  TicketsController.GetAll
//   newTicket()           "+ New ticket" button           GET    /api/contacts ContactsController.GetAll (dropdown)
//   editTicket(id)        "Edit" button in a ticket row   GET    /api/tickets/7 TicketsController.GetOne
//   saveTicket(event)     ticket form "Save" button       POST / PUT           TicketsController.Create / Update
//   deleteTicket(id)      "Delete" button in a ticket row DELETE /api/tickets/7 TicketsController.Delete
//   fillContactDropdown() newTicket(), editTicket()       GET    /api/contacts ContactsController.GetAll
//   loadContacts()        Contacts tab, search box        GET    /api/contacts ContactsController.GetAll
//   newContact()          "+ New contact" button          (none)               -
//   editContact(id)       "Edit" button in a contact row  GET    /api/contacts/3 ContactsController.GetOne
//   saveContact(event)    contact form "Save" button      POST / PUT           ContactsController.Create / Update
//   deleteContact(id)     "Delete" button in a contact row DELETE /api/contacts/3 ContactsController.Delete
//   showTab(name)         "Tickets" / "Contacts" tab      (via loadTickets / loadContacts)
//   api(), message(), $, hide, show, esc, utc  -> small helpers used by the functions above
// =====================================================================================


// =====================================================================================
// PART 1: SMALL HELPERS (used by every other function)
// =====================================================================================

// ---------- api(method, url, body) ----------
// WHAT: The ONE function that talks to the server. Every GET/POST/PUT/DELETE goes through it.
// WHY:  So we write fetch(), JSON and error handling only once, not 10 times.
// HOW:  1. fetch() sends the request to the gateway (same address as the page, so no CORS).
//       2. If there is a body (create/update), it is turned into JSON text.
//       3. If the server says "not OK" (400, 404, 503...), we read its error text
//          and THROW it, so the caller's catch { } can show it with message().
//       4. 204 No Content (after PUT/DELETE) has no body, so we return null.
//          Otherwise we return the JSON as a JavaScript object/array.
// CALLED BY: loadTickets, editTicket, saveTicket, deleteTicket, fillContactDropdown,
//            loadContacts, editContact, saveContact, deleteContact.
// EXAMPLE: api('POST', '/api/contacts', { name: 'Ravi', email: 'ravi@abc.com' })
async function api(method, url, body) {
  const res = await fetch(url, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: body ? JSON.stringify(body) : undefined
  });
  if (!res.ok) {
    // ASP.NET errors come as JSON { title: "...", detail: "..." } or as plain text
    // (e.g. "Contact 999 does not exist."). Take the most readable part.
    let text = await res.text();
    try { const p = JSON.parse(text); text = p.title || p.detail || text; } catch { }
    throw new Error(`${res.status}: ${text || res.statusText}`);
  }
  return res.status === 204 ? null : res.json();
}

// ---------- $(id) ----------
// WHAT: Short name for document.getElementById(id).
// WHY:  We read and write page elements many times; $('ticket-subject') is shorter.
// CONNECTS TO: the id="..." attributes in index.html.
const $ = id => document.getElementById(id);

// ---------- hide(id) / show(id) ----------
// WHAT: Hide or show an element by adding/removing the CSS class "hidden".
// WHY:  Used to open and close the forms (ticket-form, contact-form) and the tab sections.
// CONNECTS TO: .hidden { display: none } in style.css.
const hide = id => $(id).classList.add('hidden');
const show = id => $(id).classList.remove('hidden');

// ---------- esc(text) ----------
// WHAT: Makes text safe before we put it inside HTML (& < > " become &amp; &lt; ...).
// WHY:  Security. If someone types <script>...</script> as a ticket subject, it is
//       shown as text, not run as code (this attack is called XSS).
// USED IN: loadTickets, loadContacts, fillContactDropdown (anywhere user text goes into HTML).
const esc = s => String(s ?? '').replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

// ---------- utc(dateText) ----------
// WHAT: Turns the date text from the API into a real JavaScript Date in UTC.
// WHY:  The API saves DateTime.UtcNow, but SQL Server returns it without the "Z" at the end.
//       Without "Z" the browser thinks it is local time, and India would be 5:30 h off.
// USED IN: loadTickets ("Updated" column).
const utc = s => new Date(s.endsWith('Z') ? s : s + 'Z');

// ---------- message(text, isError) ----------
// WHAT: Shows a green (OK) or red (error) bar at the top of the page.
// WHY:  The user must see what happened: "Ticket saved." or "503: Contacts service is down".
// HOW:  Green messages disappear after 2.5 s; red ones stay until the next message.
// CONNECTS TO: <p id="message"> in index.html, .ok / .error in style.css.
function message(text, isError) {
  $('message').textContent = text;
  $('message').className = isError ? 'error' : 'ok';
  if (!isError) setTimeout(() => $('message').textContent = '', 2500);
}

// ---------- showTab(name) ----------
// WHAT: Switches between the "Tickets" and "Contacts" tabs.
// WHY:  One page, two screens. We hide one <section> and show the other.
// HOW:  name = 'tickets' or 'contacts'. Shows that section, marks its tab button as
//       active, then loads fresh data for it (loadTickets or loadContacts).
// CALLED BY: the two tab buttons in index.html: onclick="showTab('tickets')".
function showTab(name) {
  for (const t of ['tickets', 'contacts']) {
    $(t).classList.toggle('hidden', t !== name);           // <section id="tickets"> / "contacts"
    $('tab-' + t).classList.toggle('active', t === name);  // <button id="tab-tickets"> / "tab-contacts"
  }
  name === 'tickets' ? loadTickets() : loadContacts();
}


// =====================================================================================
// PART 2: TICKETS  ->  Gateway  ->  Tickets.Api (:5082)  ->  FreshDeskTicketsDb
// =====================================================================================

// ---------- loadTickets() ----------
// WHAT: Gets the ticket list and draws it in the table. Also does SEARCH and STATUS FILTER.
// WHY:  This is the "view tickets" and "search tickets" feature.
// CALLED BY: page start (last line of this file), typing in the search box
//            (oninput), changing the status dropdown (onchange), the Tickets tab,
//            and after every save/delete so the table is fresh.
// CONNECTS TO: GET /api/tickets?search=login&status=Open
//              -> Gateway "tickets-route" -> Tickets.Api :5082
//              -> TicketsController.GetAll(search, status) -> SELECT from Tickets table.
// NOTE: The "Contact" column uses t.contactName, the COPY stored in the ticket.
//       So this list works even when Contacts.Api is down (no call to it here).
async function loadTickets() {
  // encodeURIComponent makes text safe for a URL ("a b&c" -> "a%20b%26c").
  const search = encodeURIComponent($('ticket-search').value);
  const status = encodeURIComponent($('ticket-status-filter').value);
  try {
    const tickets = await api('GET', `/api/tickets?search=${search}&status=${status}`);

    // Turn each ticket object into one <tr> row, then put all rows in <tbody id="ticket-rows">.
    // The Edit/Delete buttons carry the ticket id: onclick="editTicket(7)".
    $('ticket-rows').innerHTML = tickets.map(t => `
      <tr>
        <td>${t.id}</td>
        <td><b>${esc(t.subject)}</b><br><small>${esc(t.description)}</small></td>
        <td>${esc(t.contactName)}</td>
        <td><span class="badge ${t.status}">${t.status}</span></td>
        <td>${t.priority}</td>
        <td><small>${utc(t.updatedAt).toLocaleString()}</small></td>
        <td class="actions">
          <button onclick="editTicket(${t.id})">Edit</button>
          <button class="danger" onclick="deleteTicket(${t.id})">Delete</button>
        </td>
      </tr>`).join('') || '<tr><td colspan="7">No tickets found.</td></tr>';
  } catch (e) { message(e.message, true); }
}

// ---------- fillContactDropdown(selectedId) ----------
// WHAT: Fills the "Contact" dropdown in the ticket form with all contacts.
// WHY:  A ticket must belong to a contact. The user picks one by name, and we send
//       its id (contactId) to Tickets.Api.
// HOW:  selectedId (optional) = the contact to pre-select when EDITING a ticket.
// CALLED BY: newTicket() and editTicket().
// CONNECTS TO: GET /api/contacts -> Gateway "contacts-route" -> Contacts.Api :5081
//              -> ContactsController.GetAll().
// NOTE: This is the only ticket function that needs Contacts.Api. If it is down,
//       the dropdown stays empty and a red message explains why.
async function fillContactDropdown(selectedId) {
  try {
    const contacts = await api('GET', '/api/contacts');
    // <option value="3">Anjali (anjali@campus.edu)</option>  -> value = the contact id
    $('ticket-contact').innerHTML = contacts.map(c =>
      `<option value="${c.id}" ${c.id === selectedId ? 'selected' : ''}>${esc(c.name)} (${esc(c.email)})</option>`).join('');
  } catch (e) {
    $('ticket-contact').innerHTML = '';
    message('Could not load contacts: ' + e.message, true);
  }
}

// ---------- newTicket() ----------
// WHAT: Opens an EMPTY ticket form for creating a new ticket.
// WHY:  "Create a new ticket" feature, step 1 (step 2 is saveTicket).
// HOW:  Clears all fields, sets the hidden ticket-id to '' (empty id = "new"),
//       loads the contact dropdown, then shows the form.
// CALLED BY: "+ New ticket" button: onclick="newTicket()".
// CONNECTS TO: no ticket call yet; only fillContactDropdown() -> Contacts.Api.
async function newTicket() {
  $('ticket-form').reset();
  $('ticket-id').value = '';
  $('ticket-form-title').textContent = 'New ticket';
  await fillContactDropdown();
  show('ticket-form');
}

// ---------- editTicket(id) ----------
// WHAT: Opens the ticket form FILLED with one ticket's data, ready to change.
// WHY:  "View a ticket" and "Update the ticket" feature, step 1 (step 2 is saveTicket).
// HOW:  Loads the ticket from the server (fresh data), copies each field into the form,
//       puts the id into the hidden field (id present = "update"), selects its contact.
// CALLED BY: "Edit" button in a ticket row: onclick="editTicket(7)".
// CONNECTS TO: GET /api/tickets/7 -> Tickets.Api -> TicketsController.GetOne(7).
async function editTicket(id) {
  try {
    const t = await api('GET', `/api/tickets/${id}`);
    $('ticket-id').value = t.id;
    $('ticket-subject').value = t.subject;
    $('ticket-description').value = t.description ?? '';
    $('ticket-status').value = t.status;
    $('ticket-priority').value = t.priority;
    $('ticket-form-title').textContent = `Edit ticket #${t.id}`;
    await fillContactDropdown(t.contactId);
    show('ticket-form');
  } catch (e) { message(e.message, true); }
}

// ---------- saveTicket(event) ----------
// WHAT: Sends the ticket form to the server: CREATE if new, UPDATE if editing.
// WHY:  "Create a new ticket" and "Update the ticket" feature, step 2.
// HOW:  1. event.preventDefault() stops the browser from reloading the page
//          (a normal <form> submit would reload).
//       2. Reads all form fields into one object (same field names as the C# Ticket class).
//       3. Hidden ticket-id empty  -> POST /api/tickets      (create)
//          Hidden ticket-id = 7    -> PUT  /api/tickets/7    (update)
//       4. On success: close the form, green message, reload the list.
//          On error: red message (e.g. "400: Contact 999 does not exist." or
//          "503: Contacts service is down").
// CALLED BY: the ticket form: <form id="ticket-form" onsubmit="saveTicket(event)">.
// CONNECTS TO: Tickets.Api -> TicketsController.Create / Update.
//              Those methods then CALL Contacts.Api themselves (ContactsClient) to check
//              the contact and copy its name. Service-to-service call, not from the browser!
async function saveTicket(event) {
  event.preventDefault();
  const id = $('ticket-id').value;
  const ticket = {
    subject: $('ticket-subject').value,
    description: $('ticket-description').value,
    contactId: Number($('ticket-contact').value),   // dropdown value is text, API wants a number
    status: $('ticket-status').value,
    priority: $('ticket-priority').value
  };
  try {
    if (id) await api('PUT', `/api/tickets/${id}`, ticket);
    else await api('POST', '/api/tickets', ticket);
    hide('ticket-form');
    message('Ticket saved.');
    loadTickets();
  } catch (e) { message(e.message, true); }
}

// ---------- deleteTicket(id) ----------
// WHAT: Deletes one ticket after asking "Are you sure?".
// WHY:  "Delete ticket" feature.
// HOW:  confirm() shows the browser's OK/Cancel box. Cancel -> stop. OK -> DELETE call,
//       green message, reload the list.
// CALLED BY: "Delete" button in a ticket row: onclick="deleteTicket(7)".
// CONNECTS TO: DELETE /api/tickets/7 -> Tickets.Api -> TicketsController.Delete(7).
async function deleteTicket(id) {
  if (!confirm(`Delete ticket #${id}?`)) return;
  try {
    await api('DELETE', `/api/tickets/${id}`);
    message('Ticket deleted.');
    loadTickets();
  } catch (e) { message(e.message, true); }
}


// =====================================================================================
// PART 3: CONTACTS  ->  Gateway  ->  Contacts.Api (:5081)  ->  FreshDeskContactsDb
// (Same pattern as tickets: load -> new/edit -> save -> delete.)
// =====================================================================================

// ---------- loadContacts() ----------
// WHAT: Gets the contact list and draws it in the table. Also does SEARCH.
// WHY:  "View contacts" and "Search the contacts" feature.
// CALLED BY: the Contacts tab (showTab), typing in the contact search box (oninput),
//            and after every save/delete.
// CONNECTS TO: GET /api/contacts?search=ravi -> Gateway "contacts-route"
//              -> Contacts.Api :5081 -> ContactsController.GetAll(search)
//              (searches name, email and company).
async function loadContacts() {
  const search = encodeURIComponent($('contact-search').value);
  try {
    const contacts = await api('GET', `/api/contacts?search=${search}`);
    // One <tr> per contact, put into <tbody id="contact-rows">.
    $('contact-rows').innerHTML = contacts.map(c => `
      <tr>
        <td>${c.id}</td>
        <td><b>${esc(c.name)}</b></td>
        <td>${esc(c.email)}</td>
        <td>${esc(c.phone)}</td>
        <td>${esc(c.company)}</td>
        <td class="actions">
          <button onclick="editContact(${c.id})">Edit</button>
          <button class="danger" onclick="deleteContact(${c.id})">Delete</button>
        </td>
      </tr>`).join('') || '<tr><td colspan="6">No contacts found.</td></tr>';
  } catch (e) { message(e.message, true); }
}

// ---------- newContact() ----------
// WHAT: Opens an EMPTY contact form for creating a new contact.
// WHY:  "Create a new contact" feature, step 1 (step 2 is saveContact).
// HOW:  Clears the form, hidden contact-id = '' (means "new"), shows the form.
// CALLED BY: "+ New contact" button: onclick="newContact()".
// CONNECTS TO: nothing yet (no server call until Save).
function newContact() {
  $('contact-form').reset();
  $('contact-id').value = '';
  $('contact-form-title').textContent = 'New contact';
  show('contact-form');
}

// ---------- editContact(id) ----------
// WHAT: Opens the contact form FILLED with one contact's data.
// WHY:  "View a contact" and "Update the contact" feature, step 1.
// HOW:  Loads the contact, copies fields into the form, puts the id in the hidden field.
// CALLED BY: "Edit" button in a contact row: onclick="editContact(3)".
// CONNECTS TO: GET /api/contacts/3 -> Contacts.Api -> ContactsController.GetOne(3).
//              (Tickets.Api calls this SAME endpoint when it checks a contact.)
async function editContact(id) {
  try {
    const c = await api('GET', `/api/contacts/${id}`);
    $('contact-id').value = c.id;
    $('contact-name').value = c.name;
    $('contact-email').value = c.email;
    $('contact-phone').value = c.phone ?? '';
    $('contact-company').value = c.company ?? '';
    $('contact-form-title').textContent = `Edit contact #${c.id}`;
    show('contact-form');
  } catch (e) { message(e.message, true); }
}

// ---------- saveContact(event) ----------
// WHAT: Sends the contact form: CREATE if new, UPDATE if editing.
// WHY:  "Create a new contact" and "Update the contact" feature, step 2.
// HOW:  Same as saveTicket: stop page reload, read fields into an object
//       (names match the C# Contact class), then
//          hidden contact-id empty -> POST /api/contacts     (create)
//          hidden contact-id = 3   -> PUT  /api/contacts/3   (update)
// CALLED BY: <form id="contact-form" onsubmit="saveContact(event)">.
// CONNECTS TO: Contacts.Api -> ContactsController.Create / Update.
// NOTE: Renaming a contact does NOT change old tickets (they keep their name copy).
//       Good class question: how could Tickets.Api find out? (Answer: an event.)
async function saveContact(event) {
  event.preventDefault();
  const id = $('contact-id').value;
  const contact = {
    name: $('contact-name').value,
    email: $('contact-email').value,
    phone: $('contact-phone').value,
    company: $('contact-company').value
  };
  try {
    if (id) await api('PUT', `/api/contacts/${id}`, contact);
    else await api('POST', '/api/contacts', contact);
    hide('contact-form');
    message('Contact saved.');
    loadContacts();
  } catch (e) { message(e.message, true); }
}

// ---------- deleteContact(id) ----------
// WHAT: Deletes one contact after asking "Are you sure?".
// WHY:  "Delete a contact" feature.
// CALLED BY: "Delete" button in a contact row: onclick="deleteContact(3)".
// CONNECTS TO: DELETE /api/contacts/3 -> Contacts.Api -> ContactsController.Delete(3).
// NOTE: Contacts.Api does not know about tickets, so their old tickets stay
//       (with the name copy). Each service only knows its own data.
async function deleteContact(id) {
  if (!confirm(`Delete contact #${id}? Their old tickets keep the name copy.`)) return;
  try {
    await api('DELETE', `/api/contacts/${id}`);
    message('Contact deleted.');
    loadContacts();
  } catch (e) { message(e.message, true); }
}


// =====================================================================================
// START: runs once when the page opens (index.html loads this file at the end of <body>).
// The Tickets tab is visible first, so we load the tickets.
// =====================================================================================
loadTickets();