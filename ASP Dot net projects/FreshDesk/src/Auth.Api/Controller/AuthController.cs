// FILE: Controllers/AuthController.cs
// WHAT: Login, signup, and user management for the admin.
// WHY:  The identity service: it checks passwords and gives out tokens.
//
//   POST   /api/auth/login        -> anyone: email + password -> token
//   POST   /api/auth/signup       -> anyone: a CUSTOMER makes an account -> token
//   GET    /api/auth/users        -> Admin: list all users
//   POST   /api/auth/users        -> Admin: add an Agent or Admin
//   DELETE /api/auth/users/5      -> Admin: remove a user
//
// Logout has NO endpoint: the token is not stored on the server, so the page
// simply forgets it. That is why tokens expire after 1 hour.

using Auth.Api.Clients;
using Auth.Api.Data;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthDb db, TokenService tokens, ContactsClient contacts,
                            ILogger<AuthController> log) : ControllerBase
{
    // WHAT: .NET's built-in password hasher (salt + many rounds of hashing).
    // WHY:  never write your own password hashing.
    private static readonly PasswordHasher<User> Hasher = new();

    private static readonly string[] StaffRoles = ["Agent", "Admin"];

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);

        // WHAT: same answer for "no such email" and "wrong password".
        // WHY:  do not tell an attacker which emails exist.
        if (user is null ||
            Hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
            return Unauthorized("Wrong email or password.");

        log.LogInformation("User {Id} ({Role}) logged in", user.Id, user.Role);
        return ToResponse(user);
    }

    // POST /api/auth/signup  (customers only; agents are added by the admin)
    [HttpPost("signup")]
    public async Task<ActionResult<LoginResponse>> Signup(SignupRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email) || req.Password.Length < 6)
            return BadRequest("Name, email and a password of at least 6 characters are required.");

        if (await db.Users.AnyAsync(u => u.Email == req.Email))
            return Conflict("This email already has an account.");   // 409

        // 1. Ask Contacts.Api to create the customer's contact (service-to-service call).
        int contactId;
        try
        {
            contactId = await contacts.CreateContactAsync(req.Name, req.Email, req.Phone, req.Company);
        }
        catch (Exception ex)
        {
            log.LogWarning("Contacts.Api is not answering: {Message}", ex.Message);
            return StatusCode(503, "Contacts service is down. Please try again later.");
        }

        // 2. Save the login user, linked to that contact.
        var user = new User { Name = req.Name, Email = req.Email, Role = "Customer", ContactId = contactId };
        user.PasswordHash = Hasher.HashPassword(user, req.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        // 3. Log the new customer in straight away.
        return ToResponse(user);
    }

    // GET /api/auth/users
    [HttpGet("users")]
    [Authorize(Roles = "Admin")]
    public async Task<List<UserDto>> GetUsers() =>
        await db.Users.OrderBy(u => u.Role).ThenBy(u => u.Name)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role, u.ContactId, u.CreatedAt))
            .ToListAsync();

    // POST /api/auth/users  (staff accounts: Agent or Admin)
    [HttpPost("users")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest req)
    {
        if (!StaffRoles.Contains(req.Role))
            return BadRequest("Role must be Agent or Admin. Customers sign up themselves.");
        if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email) || req.Password.Length < 6)
            return BadRequest("Name, email and a password of at least 6 characters are required.");
        if (await db.Users.AnyAsync(u => u.Email == req.Email))
            return Conflict("This email already has an account.");

        var user = new User { Name = req.Name, Email = req.Email, Role = req.Role };
        user.PasswordHash = Hasher.HashPassword(user, req.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new UserDto(user.Id, user.Name, user.Email, user.Role, user.ContactId, user.CreatedAt);
    }

    // DELETE /api/auth/users/5
    [HttpDelete("users/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        // WHAT: "sub" in the token = the id of the admin who is calling.
        if (User.FindFirst("sub")?.Value == id.ToString())
            return BadRequest("You cannot delete yourself.");

        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();

        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Builds the answer after login/signup: the token + who you are.
    private LoginResponse ToResponse(User u) =>
        new(tokens.CreateToken(u), u.Name, u.Email, u.Role, u.ContactId);
}
