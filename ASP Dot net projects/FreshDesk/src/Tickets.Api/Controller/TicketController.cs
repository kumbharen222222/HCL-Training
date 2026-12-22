using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Data;
using Tickets.Api.Models;
using Tickets.Api.Clients;
using Microsoft.AspNetCore.Authorization;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController(TicketDb db, ContactsClient contacts, ILogger<TicketsController> log) : ControllerBase
{
    private bool IsCustomer => User.IsInRole("Customer");
    private int MyContactId => int.Parse(User.FindFirst("contact_id")?.Value ?? "0");
    private bool CanSee(Ticket ticket) => !IsCustomer || ticket.ContactId == MyContactId;  
    [HttpGet]
    public async Task<List<Ticket>> GetAll(string? search, string? status)
    {
        var query = db.Tickets.AsQueryable();

        if (IsCustomer)
        {
            query = query.Where(t => t.ContactId == MyContactId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.Subject.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)) ||
                t.ContactName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetOne(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null || !CanSee(ticket))
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(Ticket ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.Subject))
        {
            return BadRequest("Subject is required.");
        }
        if (IsCustomer)
        {
            ticket.ContactId = MyContactId;
            ticket.Status = "Open";
        }
        ContactDto? contact;
        try
        {
            contact = await contacts.GetContactAsync(ticket.ContactId);

        }
        catch (Exception ex)
        {
            log.LogError(ex, "Error fetching contact {ContactId}", ticket.ContactId);
            return StatusCode(503, "Error contact service is down. please try again later.");
        }  

        if (contact is null)
        {
            return BadRequest("Contact does not exist.");
        }

        ticket.Id = 0;
        ticket.ContactName = contact.Name;
        ticket.CreatedAt = DateTime.UtcNow;
        ticket.UpdatedAt = ticket.CreatedAt;

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        log.LogInformation(
            "Ticket {Id} created for contact {ContactId}",
            ticket.Id,
            ticket.ContactId);

        return CreatedAtAction(nameof(GetOne), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Agent,Service")]
    public async Task<IActionResult> Update(int id, Ticket input)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        var contact = await contacts.GetContactAsync(input.ContactId);
        if (contact is null)
        {
            return BadRequest("Contact does not exist.");
        }

        ticket.Subject = input.Subject;
        ticket.Description = input.Description;
        ticket.Status = input.Status;
        ticket.Priority = input.Priority;
        ticket.ContactId = input.ContactId;
        ticket.ContactName = contact.Name;
        ticket.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }
        db.TicketReplies.RemoveRange(db.TicketReplies.Where(r => r.TicketId == id));
        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync();
        return NoContent();
    }
    [HttpGet("{ticketId:int}/replies")]
    public async Task<ActionResult<IEnumerable<TicketReply>>> GetReplies(int ticketId)
    {
        var replies = await db.TicketReplies.Where(r => r.TicketId == ticketId).ToListAsync();
        var ticket = await db.Tickets.FindAsync(ticketId);
        if (ticket is null || !CanSee(ticket))
        {
            return NotFound();
        }
        return await db.TicketReplies.Where(r => r.TicketId == ticketId).OrderBy(r => r.CreatedAt).ToListAsync();
    }

    [HttpPost("{ticketId:int}/replies")]
    public async Task<ActionResult<TicketReply>> AddReply(int ticketId, TicketReply req)
    {
        var ticket = await db.Tickets.FindAsync(ticketId);
        if (ticket is null || !CanSee(ticket))
        {
            return NotFound();
        }
        var reply = new TicketReply
        {
            AuthorName = User.Identity?.Name ?? "",
            AuthorRole = User.FindFirst("role")?.Value ?? "",
            Message = req.Message,
            CreatedAt = DateTime.UtcNow,
            TicketId = ticketId
        };
        db.TicketReplies.Add(reply);
        ticket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetReplies), new { ticketId = ticketId }, reply);
    }
}