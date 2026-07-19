using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Get approval status of a venue.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
public class GetVenueApprovalStatusRequest(VenuesClient client, string id) : V1ApiRequest<bool>
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <inheritdoc />
    public override async Task<bool> ExecuteAsync(CancellationToken cancellationToken = default)
        => await client.HttpClient.GetFromJsonAsync<bool>($"/v1.0/venue/{Id}/approved", cancellationToken).ConfigureAwait(false);
}
