using Contacts.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Api.Data;
public class ContactsDb(DbContextOptions<ContactsDb> options) : DbContext(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();
}