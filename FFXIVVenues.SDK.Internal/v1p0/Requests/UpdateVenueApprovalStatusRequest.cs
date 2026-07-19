using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Update approval status of a venue.
/// This endpoint requires an Authorization Key with Approve permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="approved">The approval status to be set.</param>
public class UpdateVenueApprovalStatusRequest(VenuesClient client, string id, bool approved) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the approval status to be set.
    /// </summary>
    public bool Approved { get; init; } = approved;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Id}/approved", Approved, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
