using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Update last modified date of a venue.
/// This endpoint requires an Authorization Key with Approve permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="lastModified">The last modified date to be set.</param>
public class UpdateVenueLastModifiedDateRequest(VenuesClient client, string id, DateTimeOffset lastModified) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the last modified date to be set.
    /// </summary>
    public DateTimeOffset LastModified { get; init; } = lastModified;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Id}/lastmodified", LastModified, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
