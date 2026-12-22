using Contacts.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;    

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ContactsDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContactsDb")));

    builder.Services.AddHealthChecks();

    var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ContactsDb>().Database.EnsureCreated();
}
app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();       
app.MapHealthChecks("/health");
app.Run();