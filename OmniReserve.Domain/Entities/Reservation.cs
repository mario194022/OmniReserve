using OmniReserve.Domain.Enums;
using OmniReserve.Domain.Exceptions;
namespace OmniReserve.Domain.Entities;
public class Reservation { public Guid Id { get; private set; } public Guid RoomId { get; private set; } public Guid UserId { get; private set; } public DateTime StartDate { get; private set; } public DateTime EndDate { get; private set; } public ReservationStatus Status { get; private set; } private Reservation() { } public Reservation(Guid roomId, Guid userId, DateTime startDate, DateTime endDate) { if (endDate <= startDate) throw new InvalidReservationDatesException(); Id = Guid.NewGuid(); RoomId = roomId; UserId = userId; StartDate = startDate; EndDate = endDate; Status = ReservationStatus.Confirmed; } }
