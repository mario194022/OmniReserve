using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;
public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<Room>> { private readonly IRoomRepository _roomRepository; public GetAllRoomsQueryHandler(IRoomRepository roomRepository) { _roomRepository = roomRepository; } public async Task<List<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken) => await _roomRepository.GetAllAsync(cancellationToken); }
