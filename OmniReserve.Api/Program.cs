using System.Reflection;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;
using OmniReserve.Infrastructure.Persistence;
using OmniReserve.Infrastructure.Repositories;
using Serilog;
using Serilog.Formatting.Compact;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .CreateLogger();

try
{
    Log.Information("Iniciando la aplicacion web OmniReserve...");
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();
    var pgConnectionString = builder.Configuration.GetConnectionString("OmniReserveDb") ?? throw new InvalidOperationException("Connection string OmniReserveDb not found.");
    var redisConnectionString = builder.Configuration.GetConnectionString("RedisConnection") ?? throw new InvalidOperationException("Connection string RedisConnection not found.");
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options => {
        options.SwaggerDoc("v1", new OpenApiInfo { Title = "OmniReserve API", Version = "v1", Description = "API del Hotel OmniReserve para la gestion de habitaciones y reservas." });
        var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", Type = SecuritySchemeType.ApiKey, Scheme = "Bearer", BearerFormat = "JWT", In = ParameterLocation.Header, Description = "Ingrese Bearer [espacio] y luego su token valido. Ejemplo: Bearer eyJhbGciOiJIUzI1Ni..." });
        options.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, new string[] {} } });
    });
    builder.Services.AddDbContext<ApplicationDbContext>(opt => opt.UseNpgsql(pgConnectionString));
    builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetAllRoomsQuery).Assembly));
    builder.Services.AddHealthChecks().AddNpgSql(connectionString: pgConnectionString, name: "OmniReserve_Postgres", tags: new[] { "database", "sql" }).AddRedis(redisConnectionString: redisConnectionString, name: "OmniReserve_Redis", tags: new[] { "cache", "redis" });
    var app = builder.Build();
    app.UseSerilogRequestLogging();
    if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
    app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse });
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Terminacion inesperada del host de la aplicacion.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
