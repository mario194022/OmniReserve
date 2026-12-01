using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Rooms.DTOs;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.Enums;
namespace OmniReserve.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomRepository roomRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetAll(CancellationToken ct) => Ok((await roomRepository.GetAllAsync(ct)).Select(r => new RoomDto(r.Id, r.RoomNumber, (int)r.Type, r.PricePerNight)));
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoomDto>> GetById(Guid id, CancellationToken ct) { var r = await roomRepository.GetByIdAsync(id, ct); return r is null ? NotFound() : Ok(new RoomDto(r.Id, r.RoomNumber, (int)r.Type, r.PricePerNight)); }
    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create([FromBody] CreateRoomRequest req, CancellationToken ct) { var r = new Room(req.RoomNumber, (RoomType)req.Type, req.PricePerNight); await roomRepository.AddAsync(r, ct); var dto = new RoomDto(r.Id, r.RoomNumber, (int)r.Type, r.PricePerNight); return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto); }
}
