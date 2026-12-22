namespace Auth.Api.Models;

public record LoginRequest(string Email, string Password);

public record SignupRequest(string Name, string Email, string Password, string? Phone, string? Company);

public record CreateUserRequest(string Name, string Email, string Password, string Role);

public record LoginResponse(string Token, string Name, string Email, string Role, int? ContactId);

public record UserDto(int Id, string Name, string Email, string Role, int? ContactId, DateTime CreatedAt);