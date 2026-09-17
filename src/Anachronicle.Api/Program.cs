using Anachronicle.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers & Health Checks
builder.Services.AddControllers();
builder.Services.AddHealthChecks();

// CORS for Dashboard
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// SQLite Persistence
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=data/anachronicle.db";
builder.Services.AddDbContext<AnachronicleDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

// MCP Server registration
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "Anachronicle",
            Version = "0.1.0"
        };
    })
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.UseCors();

// Docker HEALTHCHECK & standard health check
app.MapHealthChecks("/health");

// MCP Endpoint
app.MapMcp("/mcp");

// REST Controllers
app.MapControllers();

// Initialize Database automatically on startup
await DatabaseInitializer.InitializeDatabaseAsync(app.Services, app.Logger);

app.Run();

/// <summary>
/// Entry point class exposed for integration testing with WebApplicationFactory.
/// </summary>
public partial class Program { }
