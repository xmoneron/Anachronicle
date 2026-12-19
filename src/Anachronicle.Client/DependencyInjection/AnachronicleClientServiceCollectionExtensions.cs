using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Anachronicle.Client.DependencyInjection;

/// <summary>
/// Dependency injection registration extensions for <see cref="Anachronicle.Client"/>.
/// </summary>
public static class AnachronicleClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers the typed HTTP clients (<see cref="IWorkItemClient"/> and <see cref="IApiHealthClient"/>).
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configure">An action to configure <see cref="AnachronicleClientOptions"/>.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddAnachronicleClient(
        this IServiceCollection services,
        Action<AnachronicleClientOptions> configure)
    {
        services.Configure(configure);

        services.AddHttpClient<IApiHealthClient, ApiHealthClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<AnachronicleClientOptions>>().Value;
            client.BaseAddress = options.BaseAddress.NormalizeBaseAddress();
            client.Timeout = options.HealthClientTimeout;
        });

        services.AddHttpClient<IWorkItemClient, WorkItemClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<AnachronicleClientOptions>>().Value;
            client.BaseAddress = options.BaseAddress.NormalizeBaseAddress();
            client.Timeout = options.WorkItemClientTimeout;
        });

        return services;
    }

    /// <summary>
    /// Registers the opt-in SignalR real-time client (<see cref="IWorkItemRealtimeClient"/>) without an <c>IHostedService</c>.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <param name="configure">An action to configure <see cref="AnachronicleClientOptions"/>.</param>
    /// <returns>The updated <see cref="IServiceCollection"/>.</returns>
    public static IServiceCollection AddAnachronicleRealtimeClient(
        this IServiceCollection services,
        Action<AnachronicleClientOptions> configure)
    {
        services.Configure(configure);
        services.AddSingleton<IWorkItemRealtimeClient, WorkItemRealtimeClient>();

        return services;
    }
}
