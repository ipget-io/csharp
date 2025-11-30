using IPGet.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IPGet.Extensions;

/// <summary>
/// Extension methods for registering IPGet client in DI container
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds IPGet client to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configureOptions">Configuration action</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddIPGetClient(
        this IServiceCollection services,
        Action<IPGetOptions> configureOptions)
    {
        services.Configure(configureOptions);
        
        services.AddHttpClient<IIPGetClient, IPGetClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<IPGetOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }

    /// <summary>
    /// Adds IPGet client to the service collection with API token
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="apiToken">API token for authentication</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddIPGetClient(
        this IServiceCollection services,
        string apiToken)
    {
        return services.AddIPGetClient(options =>
        {
            options.ApiToken = apiToken;
        });
    }
}