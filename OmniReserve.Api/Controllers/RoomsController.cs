using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;
namespace OmniReserve.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase {
    private readonly IMediator _mediator;
    public RoomsController(IMediator mediator) { _mediator = mediator; }
    /// <summary>
    /// Obtiene la lista completa de habitaciones del hotel.
    /// </summary>
    /// <returns>Una lista de habitaciones disponibles u ocupadas.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<RoomResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRooms() => Ok(await _mediator.Send(new GetAllRoomsQuery()));
    /// <summary>
    /// Registra una nueva habitacion en el sistema.
    /// </summary>
    /// <param name="command">Estructura de datos JSON con el Numero, Tipo y Precio.</param>
    /// <returns>El identificador unico de la habitacion recien creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    ///
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///
    /// </remarks>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command) { var id = await _mediator.Send(command); return Created($"/api/rooms/{id}", id); }
}
