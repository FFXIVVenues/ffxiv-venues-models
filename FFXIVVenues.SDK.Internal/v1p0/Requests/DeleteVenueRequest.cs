using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Delete a venue.
/// This endpoint requires an Authorization Key with Delete permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
public class DeleteVenueRequest(VenuesClient client, string id) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.DeleteAsync($"/v1.0/venue/{Id}", cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
