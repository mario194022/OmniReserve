using Microsoft.EntityFrameworkCore;
using OmniReserve.Domain.Entities;
namespace OmniReserve.Infrastructure.Persistence;
public class ApplicationDbContext : DbContext { public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { } public DbSet<Room> Rooms => Set<Room>(); public DbSet<Reservation> Reservations => Set<Reservation>(); }
