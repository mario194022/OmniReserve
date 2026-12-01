using OmniReserve.Domain.Enums;
namespace OmniReserve.Domain.Entities;
public class Room { public Guid Id { get; private set; } public string Number { get; private set; } = string.Empty; public RoomType Type { get; private set; } public decimal PricePerNight { get; private set; } private Room() { } public Room(string number, RoomType type, decimal pricePerNight) { Id = Guid.NewGuid(); Number = number; Type = type; PricePerNight = pricePerNight; } }
