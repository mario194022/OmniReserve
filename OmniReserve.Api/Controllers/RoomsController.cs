using MediatR;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;
namespace OmniReserve.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase { private readonly IMediator _mediator; public RoomsController(IMediator mediator) { _mediator = mediator; } [HttpGet] public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllRoomsQuery())); }
