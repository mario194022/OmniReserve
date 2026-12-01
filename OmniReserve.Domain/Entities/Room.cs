using OmniReserve.Domain.Enums;
namespace OmniReserve.Domain.Entities;
public class Room
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string RoomNumber { get; private set; } = string.Empty;
    public RoomType Type { get; private set; } = RoomType.Single;
    public decimal PricePerNight { get; private set; }
    private Room() { }
    public Room(string roomNumber, RoomType type, decimal pricePerNight) { RoomNumber = roomNumber; Type = type; PricePerNight = pricePerNight; }
}
