using System.Net.Http.Headers;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.SDK.v1p0.Requests;
using Microsoft.Extensions.DependencyInjection;

// Todo:
// - Add caching
// - Automated retry / exponential back off (configurable)
// - Add convenience methods to Venue

namespace FFXIVVenues.SDK.v1p0;

/// <summary>
/// Implementation of the FFXIV Venues API SDK for version 1.0.
/// </summary>
public class VenuesClient : IVenuesApi
{
    internal readonly HttpClient _httpClient;
    internal readonly ResilientHttpClient _resilientHttpClient;
    internal readonly VenueCache _venueCache;

    internal ServiceProvider ServiceProvider { get; set; }
    internal HttpClient HttpClient => _httpClient;
    internal ResilientHttpClient ResilientHttpClient => _resilientHttpClient;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="VenuesClient"/> class using internal bootstrapping.
    /// </summary>
    /// <param name="configurationBuilder">An action to configure the API.</param>
    public VenuesClient(Action<ApiConfiguration>? configurationBuilder = null)
    {
        var configuration = new ApiConfiguration();
        configurationBuilder?.Invoke(configuration);

        if (configuration.ApplicationName is null || configuration.ApplicationVersion is null)
            throw new ConfigurationException();
        
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(this);
        serviceCollection.AddSingleton(configuration);
        serviceCollection.AddSingleton<VenueCache>();
        serviceCollection.AddHttpClient(nameof(ApiRequest), (client) =>
            {
                client.BaseAddress = new Uri(configuration.BaseApiUri);
                client.DefaultRequestHeaders.UserAgent.Add(
                    new ProductInfoHeaderValue("FFXIVVenues.SDK", "1.0"));
                client.DefaultRequestHeaders.UserAgent.Add(
                    new ProductInfoHeaderValue(configuration.ApplicationName, configuration.ApplicationVersion.ToString()));
                if (configuration.AuthorizationKey is not null)
                {
                    client.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", configuration.AuthorizationKey);
                }
            });
            
        serviceCollection.AddSingleton<ResilientHttpClient>(sp =>
        {
            var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ApiRequest));
            var config = sp.GetRequiredService<ApiConfiguration>();
            return new ResilientHttpClient(client, config);
        });

        this.ServiceProvider = serviceCollection.BuildServiceProvider();
        _httpClient = this.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ApiRequest));
        _resilientHttpClient = this.ServiceProvider.GetRequiredService<ResilientHttpClient>();
        _venueCache = this.ServiceProvider.GetRequiredService<VenueCache>();
    }

    /// <inheritdoc />
    public Task FlagVenueAsync(string id, FlagCategory category, string description)
        => new FlagVenueRequest(this, id, category, description).ExecuteAsync();

    /// <inheritdoc />
    public Task<byte[]?> GetVenueMediaAsync(string id)
        => new GetVenueBannerRequest(this, id).ExecuteAsync();

    /// <inheritdoc />
    public Task<IEnumerable<Venue>?> GetVenuesAsync(VenueSearchParameters? parameters = null)
        => new GetVenuesRequest(this, parameters).ExecuteAsync();

    /// <inheritdoc />
    public Task<Venue?> GetVenueAsync(string id, bool recordView = true)
        => new GetVenueRequest(this, id, recordView).ExecuteAsync();


    /// Random number generator
    public Task<int> 

}
