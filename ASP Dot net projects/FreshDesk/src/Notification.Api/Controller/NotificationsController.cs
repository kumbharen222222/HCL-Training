using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notifications.Api.Data;
using Notifications.Api.Models;
namespace Notifications.Api.Controllers;
[ApiController]
[Route("api/notifications")]
[Authorize] // no valid token → 401
public class NotificationsController(NotificationsDb db) : ControllerBase
{
// What Tickets.Api sends us. A record = a small data-only class.
public record NotifyRequest(string Event, int TicketId, string TicketSubject,
int ContactId, string To, string Priority, string Message);
// POST /api/notifications
[HttpPost]
public async Task<ActionResult<Notification>> Send(NotifyRequest req)
{
// The RULES live here, not in Tickets.Api:
// subject comes from the event, Urgent tickets also get an SMS.
var subject = req.Event switch
{
"TicketCreated"
=> $"Ticket #{req.TicketId} received"
,
"TicketReplied"
=> $"New reply on ticket #{req.TicketId}"
,
"TicketStatusChanged"
=> $"Ticket #{req.TicketId} status changed"
,
_
=> $"Update on ticket #{req.TicketId}"
};
var n = new Notification
{
Event = req.Event,
TicketId = req.TicketId,
ContactId = req.ContactId,
To = req.To,
Channel = req.Priority ==
"Urgent" ? "SMS" : "Email"
,
Subject = subject,
Message = req.Message,
CreatedAt = DateTime.UtcNow
};
db.Notifications.Add(n);
await db.SaveChangesAsync();
return Created($"/api/notifications/{n.Id}"
, n);
}
// GET /api/notifications?ticketId=7 (ticketId is optional)
[HttpGet]
public async Task<List<Notification>> GetAll(int? ticketId)
{
var query = db.Notifications.AsQueryable();// A customer sees only messages sent to them (contactId comes from the token).
if (User.IsInRole("Customer"))
{
var myContactId = int.Parse(User.FindFirst("contactId")?.Value ?? "0");
query = query.Where(n => n.ContactId == myContactId);
}
if (ticketId is not null)
query = query.Where(n => n.TicketId == ticketId);
return await query.OrderByDescending(n => n.CreatedAt).Take(100).ToListAsync();}}