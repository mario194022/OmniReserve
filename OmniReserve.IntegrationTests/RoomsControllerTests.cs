using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.Enums;
using OmniReserve.Infrastructure.Persistence;
namespace OmniReserve.IntegrationTests;
public class OmniReserveWebApplicationFactory : WebApplicationFactory<Program> { protected override void ConfigureWebHost(IWebHostBuilder builder) { builder.ConfigureServices(services => { var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)); if (descriptor != null) services.Remove(descriptor); var dbName = Guid.NewGuid().ToString(); services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(dbName)); var sp = services.BuildServiceProvider(); using var scope = sp.CreateScope(); var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); db.Database.EnsureCreated(); db.Rooms.Add(new Room("101", RoomType.Single, 100m)); db.SaveChanges(); }); } }
public class RoomsControllerTests : IClassFixture<OmniReserveWebApplicationFactory> { private readonly HttpClient _client; public RoomsControllerTests(OmniReserveWebApplicationFactory factory) { _client = factory.CreateClient(); } [Fact] public async Task GetAllRooms_ReturnsOk() { var response = await _client.GetAsync("/api/rooms"); response.EnsureSuccessStatusCode(); } }
