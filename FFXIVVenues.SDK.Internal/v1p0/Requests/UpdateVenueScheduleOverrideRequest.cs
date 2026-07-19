using System.Net.Http.Json;
using FFXIVVenues.SDK.Internal.v1p0.Models;
using FFXIVVenues.SDK.v1p0;
using FFXIVVenues.SDK.v1p0.Models;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Add/update a schedule override for a venue.
/// This endpoint requires an Authorization Key with Update permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="override">The schedule override details.</param>
public class UpdateVenueScheduleOverrideRequest(VenuesClient client, string id, ScheduleOverride @override) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the schedule override details.
    /// </summary>
    public ScheduleOverride Override { get; init; } = @override;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Id}/scheduleoverride", Override, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
