using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tickets.Api.Clients;
using Tickets.Api.Data;
using Tickets.Api.Models;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketController(
    TicketDb db,
    ContactsClient contactsClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Ticket>>> GetAll()
    {
        return await db.Tickets
            .AsNoTracking()
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ticket>> GetById(int id)
    {
        var ticket = await db.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(ticket => ticket.Id == id);

        if (ticket is null)
        {
            return NotFound();
        }

        return ticket;
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create(Ticket ticket)
    {
        if (string.IsNullOrWhiteSpace(ticket.Subject))
        {
            return BadRequest("Subject is required.");
        }

        if (ticket.ContactId <= 0)
        {
            return BadRequest("A valid ContactId is required.");
        }

        var contact = await contactsClient.GetContactByIdAsync(ticket.ContactId);
        if (contact is null)
        {
            return BadRequest("The specified contact was not found.");
        }

        ticket.Id = 0;
        ticket.Subject = ticket.Subject.Trim();
        ticket.ContactName = contact.Name;
        ticket.CreatedAt = DateTime.UtcNow;
        ticket.UpdatedAt = ticket.CreatedAt;

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            ticket);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Ticket updatedTicket)
    {
        if (string.IsNullOrWhiteSpace(updatedTicket.Subject))
        {
            return BadRequest("Subject is required.");
        }

        if (updatedTicket.ContactId <= 0)
        {
            return BadRequest("A valid ContactId is required.");
        }

        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        var contact = await contactsClient.GetContactByIdAsync(updatedTicket.ContactId);
        if (contact is null)
        {
            return BadRequest("The specified contact was not found.");
        }

        ticket.Subject = updatedTicket.Subject.Trim();
        ticket.Description = updatedTicket.Description;
        ticket.Status = updatedTicket.Status;
        ticket.Priority = updatedTicket.Priority;
        ticket.ContactId = updatedTicket.ContactId;
        ticket.ContactName = contact.Name;
        ticket.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
        {
            return NotFound();
        }

        db.Tickets.Remove(ticket);
        await db.SaveChangesAsync();

        return NoContent();
    }
}