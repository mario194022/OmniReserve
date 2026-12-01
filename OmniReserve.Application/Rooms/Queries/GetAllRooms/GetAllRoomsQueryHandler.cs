using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public class GetAllRoomsQueryHandler(IRoomRepository roomRepository, IDistributedCache cache) : IRequestHandler<GetAllRoomsQuery, List<Room>>
{
    private const string CACHE_KEY = "rooms_catalog";

    public async Task<List<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        var cachedData = await cache.GetStringAsync(CACHE_KEY, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            return JsonSerializer.Deserialize<List<Room>>(cachedData)!;
        }

        var rooms = await roomRepository.GetAllAsync(cancellationToken);
        var cacheOptions = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) };
        await cache.SetStringAsync(CACHE_KEY, JsonSerializer.Serialize(rooms), cacheOptions, cancellationToken);

        return rooms;
    }
}
