using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Application.Reservations.Queries.GetAllReservations;
using OmniReserve.Domain.Constants;

namespace OmniReserve.Api.Controllers;

public record CreateReservationRequest(
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("all")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> GetAllReservations()
    {
        var query = new GetAllReservationsQuery();
        var reservations = await _mediator.Send(query);

        return Ok(reservations);
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
    {
        var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized("Token inválido: no contiene un identificador de usuario válido.");
        }

        var command = new CreateReservationCommand(
            RoomId: request.RoomId,
            UserId: userId,
            StartDate: request.StartDate,
            EndDate: request.EndDate);

        var reservationId = await _mediator.Send(command);

        return Ok(reservationId);
    }
}
