using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
namespace OmniReserve.Infrastructure.Persistence.Repositories;
public class RoomRepository(ApplicationDbContext context) : IRoomRepository
{
    public async Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default) => await context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
    public async Task<Room?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => await context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    public async Task AddAsync(Room room, CancellationToken cancellationToken = default) { await context.Rooms.AddAsync(room, cancellationToken); await context.SaveChangesAsync(cancellationToken); }
}
