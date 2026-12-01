namespace OmniReserve.Application.Users.DTOs;

public record RegisterUserRequest(string Name, string Email, string Password);
public record LoginUserRequest(string Email, string Password);
