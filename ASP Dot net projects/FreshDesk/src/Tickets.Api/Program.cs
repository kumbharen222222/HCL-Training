using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<ContactsClient>(client =>
{
    client.BaseAddress = new Uri(contactsApiBaseUrl, UriKind.Absolute);
});
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwt["Key"]!)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });


builder.Services.AddAuthorization();

builder.Services.AddHealthChecks();

var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<TicketDb>().Database.EnsureCreated();
}

app.MapOpenApi();
app.MapScalarApiReference();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");


app.Run();