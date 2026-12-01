namespace OmniReserve.Domain.Exceptions;
public class DomainException : Exception { public DomainException(string message) : base(message) { } }
public class RoomNotAvailableException : DomainException { public RoomNotAvailableException() : base("La habitacion no esta disponible en las fechas seleccionadas.") { } }
public class InvalidReservationDatesException : DomainException { public InvalidReservationDatesException() : base("La fecha de salida debe ser posterior a la fecha de entrada.") { } }
