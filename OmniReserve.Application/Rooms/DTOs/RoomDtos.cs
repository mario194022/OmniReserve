using System.ComponentModel.DataAnnotations;

namespace OmniReserve.Application.Rooms.DTOs;

public record RoomDto(Guid Id, string RoomNumber, int Type, decimal PricePerNight);

public record CreateRoomRequest(
    [Required] string RoomNumber,
    [Range(1, 10)] int Type,
    [Range(0.01, 100000)] decimal PricePerNight);
