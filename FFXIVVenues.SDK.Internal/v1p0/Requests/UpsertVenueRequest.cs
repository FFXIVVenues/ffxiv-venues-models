using System.Net.Http.Json;
using FFXIVVenues.SDK.Internal.v1p0.Models;
using FFXIVVenues.SDK.v1p0;
using FFXIVVenues.SDK.v1p0.Models;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Create or update a venue.
/// This endpoint requires an Authorization Key with Create permission if the venue does not yet exist, or the Update permission if the venue already exists.
/// If the id on the venue does not match the id given then the request will fail.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="venue">The venue object to be updated or created.</param>
public class UpsertVenueRequest(VenuesClient client, Venue venue) : V1ApiRequest
{
    /// <summary>
    /// Gets the venue object to be updated or created.
    /// </summary>
    public Venue Venue { get; init; } = venue;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Venue.Id}", Venue, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
