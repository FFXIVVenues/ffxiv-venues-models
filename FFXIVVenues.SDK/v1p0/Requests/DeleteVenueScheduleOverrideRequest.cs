using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;

namespace FFXIVVenues.SDK.v1p0.Requests;

/// <summary>
/// Delete a schedule override for a venue.
/// This endpoint requires an Authorization Key with Update permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="from">The start time of the override to be deleted.</param>
/// <param name="to">The end time of the override to be deleted.</param>
public class DeleteVenueScheduleOverrideRequest(VenuesClient client, string id, DateTimeOffset from, DateTimeOffset to) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the start time of the override to be deleted.
    /// </summary>
    public DateTimeOffset From { get; init; } = from;

    /// <summary>
    /// Gets the end time of the override to be deleted.
    /// </summary>
    public DateTimeOffset To { get; init; } = to;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.HttpClient.DeleteAsync($"/v1.0/venue/{Id}/scheduleoverride?from={Uri.EscapeDataString(From.ToString("o"))}&to={Uri.EscapeDataString(To.ToString("o"))}", cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
