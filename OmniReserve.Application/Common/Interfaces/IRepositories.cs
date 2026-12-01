using OmniReserve.Domain.Entities;
namespace OmniReserve.Application.Common.Interfaces;
public interface IReservationRepository { Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime startDate, DateTime endDate, CancellationToken ct = default); Task AddAsync(Reservation reservation, CancellationToken ct = default); }
public interface IRoomRepository { Task<List<Room>> GetAllAsync(CancellationToken ct = default); Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default); Task AddAsync(Room room, CancellationToken ct = default); }
