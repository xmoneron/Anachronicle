using Microsoft.Extensions.DependencyInjection;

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
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        throw new NotImplementedException("Implemented in Step 3.");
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
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        throw new NotImplementedException("Implemented in Step 3.");
    }
}
