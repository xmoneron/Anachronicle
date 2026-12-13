using Anachronicle.Api.Application.WorkItems.Commands.WorkItemInitialize;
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
builder.Services.AddValidatorsFromAssemblyContaining<WorkItemInitializeCommandValidator>();

// MCP Server registration
builder.Services.AddSingleton<IWorkItemMarkdownFormatter, WorkItemMarkdownFormatter>();
builder.Services
    .AddMcpServer(options =>
    {
        options.ServerInfo = new()
        {
            Name = "Anachronicle",
            Version = "0.1.0"
        };
        options.ServerInstructions =
            "Anachronicle tracks persistent work item context across AI agents. " +
            "Use work_item_list_active to find work, then work_item_get for full context and todo [#id] values. " +
            "Log detailed decisions or investigation traces via work_item_add_note and cite them in ContextSummary as [note #id]. " +
            "Keep ContextSummary concise and pass lastKnownUpdatedAtUtc (from work_item_get) to work_item_update_context to avoid overwriting concurrent updates. " +
            "Only call work_item_list_notes (paginated with limit/offset) when you need detailed history beyond ContextSummary.";
    })
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

app.UseCors();

// Docker HEALTHCHECK & standard health check
app.MapHealthChecks("/health");

// SignalR Hub Endpoint
app.MapHub<WorkItemsHub>("/hubs/work-items");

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
