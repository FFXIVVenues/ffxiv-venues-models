using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Update added date of a venue.
/// This endpoint requires an Authorization Key with Approve permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="addedDate">The added date to be set.</param>
public class UpdateVenueAddedDateRequest(VenuesClient client, string id, DateTimeOffset addedDate) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the added date to be set.
    /// </summary>
    public DateTimeOffset AddedDate { get; init; } = addedDate;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Id}/added", AddedDate, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
