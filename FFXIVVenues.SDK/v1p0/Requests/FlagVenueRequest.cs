using System.Net.Http.Json;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK.v1p0.Requests;

/// <summary>
/// Flags a venue for inappropriate content, incorrect information, or empty venue.
/// If the venue has been flagged already recently by the address, subsequent flags will be ignored.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The ID of the venue to be flagged.</param>
/// <param name="category">The category of the flag.</param>
/// <param name="description">Additional description for the flag.</param>
public class FlagVenueRequest(VenuesClient client, string id, FlagCategory category, string description) : V1ApiRequest
{
    /// <summary>
    /// Gets the ID of the venue to be flagged.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the category of the flag.
    /// </summary>
    public FlagCategory Category { get; init; } = category;

    /// <summary>
    /// Gets additional description for the flag.
    /// </summary>
    public string Description { get; init; } = description;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var flagDto = new FlagDto
        {
            VenueId = Id,
            Category = Category,
            Description = Description
        };
        var response = await client.HttpClient.PutAsJsonAsync($"/v1.0/venue/{Id}/flag", flagDto, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
    
}
