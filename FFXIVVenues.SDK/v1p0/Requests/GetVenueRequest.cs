using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK.v1p0.Requests;

/// <summary>
/// Get specific venue by Id.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="recordView">Whether to record this as a view of the venue by a user in telemetry.</param>
public class GetVenueRequest(VenuesClient client, string id, bool recordView = true) : V1ApiRequest<Venue?>
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets a value indicating whether to record this as a view of the venue by a user in telemetry.
    /// </summary>
    public bool RecordView { get; init; } = recordView;

    /// <inheritdoc />
    public override async Task<Venue?> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var dto = await client.HttpClient.GetFromJsonAsync<VenueDto>($"/v1.0/venue/{Id}?recordView={RecordView.ToString().ToLower()}", cancellationToken).ConfigureAwait(false);
        if (dto is null) return null;
        return new Venue(client, dto);
    }
}
