using System.Net;
using System.Text;
using System.Text.Json;
namespace OmniReserve.IntegrationTests;
public class RoomsControllerTests
{
    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/rooms");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        var response = await client.GetAsync($"/api/rooms/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        var badPayload = new { RoomNumber = "", Type = 0, PricePerNight = -10 };
        using var content = new StringContent(JsonSerializer.Serialize(badPayload), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("/api/rooms", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        await using var factory = new OmniReserveWebApplicationFactory();
        using var client = factory.CreateClient();
        var newRoom = new { RoomNumber = "999", Type = 2, PricePerNight = 500m };
        using var content = new StringContent(JsonSerializer.Serialize(newRoom), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("/api/rooms", content);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }
}
