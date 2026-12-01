namespace OmniReserve.Application.Rooms.DTOs;

public record RoomCatalogDto(Guid Id, string RoomNumber, string Type, decimal PricePerNight);
