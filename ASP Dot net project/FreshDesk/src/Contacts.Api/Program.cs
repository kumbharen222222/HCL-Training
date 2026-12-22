using Contacts.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("ContactsDb")
    ?? throw new InvalidOperationException(
        "Configuration value 'ConnectionStrings:ContactsDb' is required.");

builder.Services.AddDbContext<ContactsDb>(options =>
    options.UseSqlite(connectionString));

var jwt = builder.Configuration.GetSection("Jwt");
var encodedKey = jwt["Key"]
    ?? throw new InvalidOperationException("Configuration value 'Jwt:Key' is required.");
var issuer = jwt["Issuer"]
    ?? throw new InvalidOperationException("Configuration value 'Jwt:Issuer' is required.");
var audience = jwt["Audience"]
    ?? throw new InvalidOperationException("Configuration value 'Jwt:Audience' is required.");

var keyBytes = Convert.FromBase64String(encodedKey);
if (keyBytes.Length < 32)
{
    throw new InvalidOperationException("The JWT signing key must be at least 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider
        .GetRequiredService<ContactsDb>()
        .Database
        .EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();