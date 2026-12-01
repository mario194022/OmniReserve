namespace OmniReserve.Domain.Entities;

public class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoomNumber { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
}
