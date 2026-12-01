using MediatR;
using OmniReserve.Application.Common.Interfaces;
namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;
public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<RoomResponseDto>> { private readonly IRoomRepository _roomRepository; public GetAllRoomsQueryHandler(IRoomRepository roomRepository) { _roomRepository = roomRepository; } public async Task<List<RoomResponseDto>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken) { var rooms = await _roomRepository.GetAllAsync(cancellationToken); return rooms.Select(r => new RoomResponseDto(r.Id, r.Number, r.Type, r.PricePerNight)).ToList(); } }
