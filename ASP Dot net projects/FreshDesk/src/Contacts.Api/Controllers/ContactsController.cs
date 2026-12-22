using Contacts.Api.Data;
using Contacts.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Api.Controllers;

[ApiController]
[Route("api/contacts")]
[Authorize]
public class ContactsController(ContactsDb db, ILogger<ContactsController> log) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin,Agent")]
    // WHAT: "search" comes from the URL (?search=ram). It is optional (string? = may be null).
    public async Task<List<Contact>> GetAll(string? search)
    {
        // Method body is collapsed in the image.
        var query = db.Contacts.AsQueryable();
        if(!string.IsNullOrEmpty(search))
        {
            query = query.Where(c => c.Name.Contains(search) || c.Email.Contains(search)
            || (c.Company != null && c.Company.Contains(search)));
        }
        return await query.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Contact>> GetOne(int id)
    {
       
        if(User.IsInRole("Customer")&& !User.HasClaim("contact_id", id.ToString()))
        {
            return Forbid();
        }

 var contact = await db.Contacts.FindAsync(id);
 return contact is null ? NotFound() : Ok(contact);
    }
    [HttpPost]
    [Authorize(Roles = "Service,Admin,Agent")]
    public async Task<ActionResult<Contact>> Create(Contact contact)
    {
        if (string.IsNullOrWhiteSpace(contact.Name) || string.IsNullOrWhiteSpace(contact.Email))
        {
            return BadRequest("Name and Email are required.");
        }
        contact.Id = 0;
        contact.CreatedAt = DateTime.UtcNow;

        db.Contacts.Add(contact);
        await db.SaveChangesAsync();
        log.LogInformation("Contact {Id} created", contact.Id);

        return CreatedAtAction(nameof(GetOne), new { id = contact.Id }, contact);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<ActionResult<Contact>> Update(int id, Contact updatedContact)
    {
        var contact = await db.Contacts.FindAsync(id);
        if (contact is null) return NotFound();

        contact.Name = updatedContact.Name;
        contact.Email = updatedContact.Email;
        contact.Phone = updatedContact.Phone;
        contact.Company = updatedContact.Company;
        await db.SaveChangesAsync();
        return NoContent();
    
}
[HttpDelete("{id:int}")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Delete(int id)
{
    var contact = await db.Contacts.FindAsync(id);
    if (contact is null) return NotFound();

    db.Contacts.Remove(contact);
    await db.SaveChangesAsync();
    

    return NoContent();
}} 