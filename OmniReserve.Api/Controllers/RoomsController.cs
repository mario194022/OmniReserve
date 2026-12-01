using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Rooms.DTOs;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private static readonly List<RoomDto> Rooms =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "101", 1, 90.00m),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "202", 2, 145.00m)
    ];

    [HttpGet]
    public ActionResult<IEnumerable<RoomDto>> GetAll() => Ok(Rooms);

    [HttpGet("{id:guid}")]
    public ActionResult<RoomDto> GetById(Guid id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public ActionResult<RoomDto> Create([FromBody] CreateRoomRequest request)
    {
        var created = new RoomDto(Guid.NewGuid(), request.RoomNumber, request.Type, request.PricePerNight);
        Rooms.Add(created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
