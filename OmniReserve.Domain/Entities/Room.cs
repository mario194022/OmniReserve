using OmniReserve.Domain.Enums;

namespace OmniReserve.Domain.Entities;

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoomNumber { get; set; } = string.Empty;
    public RoomType Type { get; set; } = RoomType.Standard;
    public decimal PricePerNight { get; set; }
}
