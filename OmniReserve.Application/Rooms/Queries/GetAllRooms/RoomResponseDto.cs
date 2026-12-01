using OmniReserve.Domain.Enums;
namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;
public record RoomResponseDto(Guid Id, string Number, RoomType Type, decimal PricePerNight);
