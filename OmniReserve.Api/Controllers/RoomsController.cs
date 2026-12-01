using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.DTOs;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class RoomsController : ControllerBase
{
    private static readonly List<RoomCatalogDto> Rooms =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "101", "Standard", 85.00m),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "205", "Suite", 160.00m)
    ];

    [HttpGet]
    public ActionResult<IEnumerable<RoomCatalogDto>> GetAll() => Ok(Rooms);

    [HttpGet("{id:guid}")]
    public ActionResult<RoomCatalogDto> GetById(Guid id)
    {
        var room = Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }
}
