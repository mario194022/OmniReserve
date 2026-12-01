using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
namespace OmniReserve.Infrastructure.Persistence.Repositories;
public class RoomRepository(ApplicationDbContext context) : IRoomRepository
{
    public async Task<List<Room>> GetAllAsync(CancellationToken ct = default) => await context.Rooms.AsNoTracking().ToListAsync(ct);
    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken ct = default) => await context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);
    public async Task AddAsync(Room room, CancellationToken ct = default) { await context.Rooms.AddAsync(room, ct); await context.SaveChangesAsync(ct); }
}
