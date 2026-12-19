using Anachronicle.Client;
using Anachronicle.Client.DependencyInjection;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Anachronicle.Tests.Unit.Client;

public class AnachronicleClientServiceCollectionExtensionsTests
{
    [Fact]
    public void AddAnachronicleClient_RegistersHttpClientsOnly_WithoutRealtimeOrHostedService()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddAnachronicleClient(options =>
        {
            options.BaseAddress = new Uri("http://localhost:5000");
        });

        using var provider = services.BuildServiceProvider();

        provider.GetService<IWorkItemClient>().Should().NotBeNull();
        provider.GetService<IApiHealthClient>().Should().NotBeNull();
        provider.GetService<IWorkItemRealtimeClient>().Should().BeNull();
        provider.GetServices<IHostedService>().Should().BeEmpty();
    }

    [Fact]
    public async Task AddAnachronicleRealtimeClient_RegistersRealtimeClient_WithoutHostedService()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddAnachronicleRealtimeClient(options =>
        {
            options.BaseAddress = new Uri("http://localhost:5000");
        });

        await using var provider = services.BuildServiceProvider();

        provider.GetService<IWorkItemRealtimeClient>().Should().NotBeNull();
        provider.GetServices<IHostedService>().Should().BeEmpty();
    }
}
