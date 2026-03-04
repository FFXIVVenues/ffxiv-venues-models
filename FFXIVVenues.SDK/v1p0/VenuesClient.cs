using System.Net.Http.Headers;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.SDK.v1p0.Requests;
using Microsoft.Extensions.DependencyInjection;


// Todo:
// - Change how it gets venue media
// - Hide authenticated requests (maybe a authed client and a pub client)
// - Automated retry (configurable)
//    - Add "Delete", "Flag" etc on to Models


namespace FFXIVVenues.SDK.v1p0;

/// <summary>
/// Implementation of the FFXIV Venues API SDK for version 1.0.
/// </summary>
public class VenuesClient : IVenuesApi
{
    private readonly HttpClient _httpClient;
    private readonly VenueCache _venueCache;

    internal ServiceProvider ServiceProvider { get; set; }
    internal HttpClient HttpClient => _httpClient;
    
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
            
        this.ServiceProvider = serviceCollection.BuildServiceProvider();
        _httpClient = this.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(ApiRequest));
        _venueCache = this.ServiceProvider.GetRequiredService<VenueCache>();
    }

    /// <inheritdoc />
    public Task FlagVenueAsync(string id, FlagCategory category, string description)
        => new FlagVenueRequest(this, id, category, description).ExecuteAsync();

    /// <inheritdoc />
    public Task<byte[]> GetVenueMediaAsync(string id)
        => new GetVenueBannerRequest(this, id).ExecuteAsync();

    /// <inheritdoc />
    public Task UploadVenueMediaAsync(string id, byte[] imageData, string contentType)
        => new UploadVenueBannerRequest(this, id, imageData, contentType).ExecuteAsync();

    /// <inheritdoc />
    public Task DeleteVenueMediaAsync(string id)
        => new DeleteVenueMediaRequest(this, id).ExecuteAsync();

    /// <inheritdoc />
    public Task<IEnumerable<Venue>?> GetVenuesAsync(VenueSearchParameters? parameters = null)
        => new GetVenuesRequest(this, parameters).ExecuteAsync();

    /// <inheritdoc />
    public Task<Venue?> GetVenueAsync(string id, bool recordView = true)
        => new GetVenueRequest(this, id, recordView).ExecuteAsync();

    /// <inheritdoc />
    public Task UpsertVenueAsync(string id, Venue venue)
        => new UpsertVenueRequest(this, venue).ExecuteAsync();

    /// <inheritdoc />
    public Task DeleteVenueAsync(string id)
        => new DeleteVenueRequest(this, id).ExecuteAsync();

    /// <inheritdoc />
    public Task<bool> GetVenueApprovalStatusAsync(string id)
        => new GetVenueApprovalStatusRequest(this, id).ExecuteAsync();

    /// <inheritdoc />
    public Task UpdateVenueApprovalStatusAsync(string id, bool approved)
        => new UpdateVenueApprovalStatusRequest(this, id, approved).ExecuteAsync();

    /// <inheritdoc />
    public Task UpdateVenueAddedDateAsync(string id, DateTimeOffset addedDate)
        => new UpdateVenueAddedDateRequest(this, id, addedDate).ExecuteAsync();

    /// <inheritdoc />
    public Task UpdateVenueLastModifiedDateAsync(string id, DateTimeOffset lastModified)
        => new UpdateVenueLastModifiedDateRequest(this, id, lastModified).ExecuteAsync();

    /// <inheritdoc />
    public Task UpdateVenueScheduleOverrideAsync(string id, ScheduleOverride @override)
        => new UpdateVenueScheduleOverrideRequest(this, id, @override).ExecuteAsync();

    /// <inheritdoc />
    public Task DeleteVenueScheduleOverrideAsync(string id, DateTimeOffset from, DateTimeOffset to)
        => new DeleteVenueScheduleOverrideRequest(this, id, from, to).ExecuteAsync();
    
}
