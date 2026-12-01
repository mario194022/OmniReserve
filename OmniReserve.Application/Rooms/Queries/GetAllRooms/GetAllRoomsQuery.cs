using MediatR;
namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;
public record GetAllRoomsQuery() : IRequest<List<RoomResponseDto>>;
