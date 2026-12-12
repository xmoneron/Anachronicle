using Anachronicle.Dashboard.Components;
using Anachronicle.Dashboard.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure HttpClient for Anachronicle.Api
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5000";
builder.Services.AddHttpClient<IApiHealthService, ApiHealthService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(5);
});
builder.Services.AddHttpClient<ITaskService, TaskService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Configure Markdown Renderer
builder.Services.AddSingleton<IMarkdownRenderer, MarkdownRenderer>();

// Configure Real-time SignalR Service
builder.Services.AddSingleton<TaskRealtimeService>();
builder.Services.AddSingleton<ITaskRealtimeService>(sp => sp.GetRequiredService<TaskRealtimeService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<TaskRealtimeService>());

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
