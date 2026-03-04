using FFXIVVenues.SDK.v1p0;
using Microsoft.Extensions.DependencyInjection;

namespace FFXIVVenues.SDK;

/// <summary>
/// Extension methods for registering the FFXIV Venues API SDK in the service collection.
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Adds the FFXIV Venues API SDK to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">An optional action to configure the API.</param>
    /// <returns>The updated service collection.</returns>
    internal static IServiceCollection AddVenuesClientV1(this IServiceCollection services, Action<ApiConfiguration>? configure = null)
        => services.AddSingleton(new VenuesClient(configure));
}