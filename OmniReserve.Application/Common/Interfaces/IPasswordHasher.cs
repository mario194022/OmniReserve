namespace OmniReserve.Application.Common.Interfaces; public interface IPasswordHasher { string Hash(string p); bool Verify(string p, string h); }
