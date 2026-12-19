using Anachronicle.Client.DependencyInjection;
using Anachronicle.Dashboard.Components;
using Anachronicle.Dashboard.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure Anachronicle HTTP & opt-in SignalR clients
var apiBaseUrl = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5000");
builder.Services.AddAnachronicleClient(options => options.BaseAddress = apiBaseUrl);
builder.Services.AddAnachronicleRealtimeClient(options => options.BaseAddress = apiBaseUrl);
builder.Services.AddHostedService<WorkItemRealtimeHostedService>();

// Configure Markdown Renderer
builder.Services.AddSingleton<IMarkdownRenderer, MarkdownRenderer>();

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
