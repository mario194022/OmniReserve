using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.Exceptions;
namespace OmniReserve.Application.Reservations.Commands.CreateReservation;
public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, Guid> { private readonly IReservationRepository _reservationRepository; public CreateReservationCommandHandler(IReservationRepository reservationRepository) { _reservationRepository = reservationRepository; } public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken) { var isAvailable = await _reservationRepository.IsRoomAvailableAsync(request.RoomId, request.StartDate, request.EndDate, cancellationToken); if (!isAvailable) throw new RoomNotAvailableException(); var reservation = new Reservation(request.RoomId, request.UserId, request.StartDate, request.EndDate); await _reservationRepository.AddAsync(reservation, cancellationToken); return reservation.Id; } }
