using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Tickets.Api.Data;
using Tickets.Api.Clients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<TicketDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
var contactsApiBaseUrl = builder.Configuration["ContactsApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "Configuration value 'ContactsApi:BaseUrl' is required.");

builder.Services.AddHttpClient<ContactsClient>(client =>
{
    client.BaseAddress = new Uri(contactsApiBaseUrl, UriKind.Absolute);
});
builder.Services.AddHealthChecks();

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<TicketDb>().Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();
app.MapHealthChecks("/health");


app.Run();