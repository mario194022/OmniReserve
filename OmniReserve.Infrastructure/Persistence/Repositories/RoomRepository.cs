using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Infrastructure.Persistence.Repositories;

public class RoomRepository(ApplicationDbContext context) : IRoomRepository
{
    public async Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
}
