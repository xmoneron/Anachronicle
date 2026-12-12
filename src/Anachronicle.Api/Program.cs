using Anachronicle.Api.Application.Tasks.Commands.TaskInitialize;
using Anachronicle.Api.Common.Behaviors;
using Anachronicle.Api.Hubs;
using Anachronicle.Api.Infrastructure.Persistence;
using Anachronicle.Api.Mcp.Formatting;
using FluentValidation;
using Mediator;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers, SignalR, Time & Health Checks
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddControllers();
builder.Services.AddSignalR();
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

// PostgreSQL Persistence
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Host=localhost;Port=5432;Database=anachronicle;Username=postgres;Password=postgres";
builder.Services.AddDbContext<AnachronicleDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Mediator, Pipeline Behaviors & FluentValidation
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
});
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidatorsFromAssemblyContaining<TaskInitializeCommandValidator>();

// MCP Server registration
builder.Services.AddSingleton<ITaskMarkdownFormatter, TaskMarkdownFormatter>();
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "Anachronicle",
            Version = "0.1.0"
        };
        options.ServerInstructions =
            "Anachronicle tracks persistent task context across AI agents. " +
            "Use task_list_active to find work, then task_get for full context and todo [#id] values. " +
            "Log detailed decisions or investigation traces via task_add_note and cite them in ContextSummary as [note #id]. " +
            "Keep ContextSummary concise and pass lastKnownUpdatedAtUtc (from task_get) to task_update_context to avoid overwriting concurrent updates. " +
            "Only call task_list_notes (paginated with limit/offset) when you need detailed history beyond ContextSummary.";
    })
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.UseCors();

// Docker HEALTHCHECK & standard health check
app.MapHealthChecks("/health");

// SignalR Hub Endpoint
app.MapHub<TasksHub>("/hubs/tasks");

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
