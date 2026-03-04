using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK.v1p0.Requests;

/// <summary>
/// Get approved venues matching given parameters, if none provided then get all approved venue.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="parameters">The search and filter parameters.</param>
public class GetVenuesRequest(VenuesClient client, VenueSearchParameters? parameters) : V1ApiRequest<IEnumerable<Venue>?>
{
    /// <summary>
    /// Gets the search and filter parameters.
    /// </summary>
    public VenueSearchParameters? Parameters { get; init; } = parameters;

    /// <inheritdoc />
    public override async Task<IEnumerable<Venue>?> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var queryString = "";
        if (Parameters != null)
        {
            var query = new List<string>();
            if (Parameters.Search != null) query.Add($"Search={Uri.EscapeDataString(Parameters.Search)}");
            if (Parameters.Manager != null) query.Add($"Manager={Uri.EscapeDataString(Parameters.Manager)}");
            if (Parameters.DataCenter != null) query.Add($"DataCenter={Uri.EscapeDataString(Parameters.DataCenter)}");
            if (Parameters.World != null) query.Add($"World={Uri.EscapeDataString(Parameters.World)}");
            if (Parameters.Tags != null) query.Add($"Tags={Uri.EscapeDataString(Parameters.Tags)}");
            if (Parameters.HasBanner.HasValue) query.Add($"HasBanner={Parameters.HasBanner.Value.ToString().ToLower()}");
            if (Parameters.Approved.HasValue) query.Add($"Approved={Parameters.Approved.Value.ToString().ToLower()}");
            if (Parameters.Open.HasValue) query.Add($"Open={Parameters.Open.Value.ToString().ToLower()}");
            if (Parameters.WithinWeek.HasValue) query.Add($"WithinWeek={Parameters.WithinWeek.Value.ToString().ToLower()}");
            queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
        }

        var dtos = client.HttpClient.GetFromJsonAsAsyncEnumerable<VenueDto>($"/v1.0/venue{queryString}", 
            cancellationToken).ConfigureAwait(false);
        var venues = new List<Venue>();
        await foreach (var dto in dtos)
            if (dto is not null)
                venues.Add(new Venue(client, dto));
        
        return venues;
    }
}
