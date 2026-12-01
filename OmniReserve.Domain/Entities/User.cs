using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Domain.Entities;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Email Email { get; init; } = null!;
    public string PasswordHash { get; init; } = null!;
}
