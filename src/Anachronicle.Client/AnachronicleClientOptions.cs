namespace Anachronicle.Client;

/// <summary>
/// Configuration options for connecting to the Anachronicle HTTP API and SignalR hub.
/// </summary>
public sealed class AnachronicleClientOptions
{
    /// <summary>
    /// Gets or sets the base URI of the Anachronicle API server.
    /// </summary>
    public Uri BaseAddress { get; set; } = new("http://localhost:5000/");

    /// <summary>
    /// Gets or sets the HTTP request timeout for work item operations.
    /// </summary>
    public TimeSpan WorkItemClientTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Gets or sets the HTTP request timeout for health check operations.
    /// </summary>
    public TimeSpan HealthClientTimeout { get; set; } = TimeSpan.FromSeconds(5);
}
