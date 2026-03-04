using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using Microsoft.Extensions.DependencyInjection;

namespace FFXIVVenues.SDK.v1p0.Requests;

/// <summary>
/// Gets a venue's image.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
public class GetVenueBannerRequest(VenuesClient client, string id, Venue? venue = null) : V1ApiRequest<byte[]>
{
    /// <summary>
    /// The Id of venue to get the splash image for.
    /// </summary>
    public string Id { get; init; } = id;
    
    /// <summary>
    /// The venue to get the splash image for.
    /// </summary>
    public Venue? Venue { get; init; } = venue;

    /// <inheritdoc />
    public override async Task<byte[]?> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (Venue is { BannerUri: null })
            return null;
        
        var bannerUri = Venue?.BannerUri;
        if (bannerUri is null)
        {
            var fetchedVenue = await client.HttpClient.GetFromJsonAsync<VenueDto>($"/v1.0/venue/{Id}", 
                    cancellationToken).ConfigureAwait(false);
            bannerUri = fetchedVenue?.BannerUri;
        }
        
        if (bannerUri is null)
            return null;
        
        var bannerHttpRequest = client.ServiceProvider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(GetVenueBannerRequest));
        return await bannerHttpRequest.GetByteArrayAsync(bannerUri, cancellationToken).ConfigureAwait(false);
    }
}
