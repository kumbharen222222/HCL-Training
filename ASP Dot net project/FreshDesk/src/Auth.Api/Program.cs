using Auth.Api.Data;
using Auth.Api.Services;
using Auth.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Auth.Api.Clients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AuthDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<TokenService>();

builder.Services.AddHttpClient<ContactsClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ContactsApi:BaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(10);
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

    using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDb>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        var hasher = new PasswordHasher<User>();
        var admin = new User{Name = "Admin", Email = "admin@example.com",Role = "Admin"};
        var agent = new User{Name = "Agent", Email = "agent@example.com",Role = "Agent"};
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
        agent.PasswordHash = hasher.HashPassword(agent, "Agent123!");
        db.Users.Add(admin);
        db.Users.Add(agent);
        db.SaveChanges();
    }
       app.MapOpenApi();
       app.MapScalarApiReference();

       app.MapControllers();
       app.MapHealthChecks("/health");

       app.UseAuthentication();
       app.UseAuthorization();
       app.Run();
}
