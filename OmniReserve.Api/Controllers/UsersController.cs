using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Users.DTOs;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class UsersController : ControllerBase
{
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterUserRequest request)
        => Created(string.Empty, new { request.Email, Message = "Usuario registrado." });

    [HttpPost("login")]
    [EnableRateLimiting("AuthLimit")]
    public IActionResult Login([FromBody] LoginUserRequest request)
        => Ok(new { Token = $"jwt-token-for-{request.Email}" });
}
