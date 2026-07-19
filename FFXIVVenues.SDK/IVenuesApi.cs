using FFXIVVenues.SDK.v1p0;
using FFXIVVenues.SDK.v1p0.Dtos;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK;

/// <summary>
/// The main entry point for the FFXIV Venues API SDK.
/// Provides methods for flagging venues, managing media, and managing venue information.
/// </summary>
public interface IVenuesApi
{
    /// <summary>
    /// Flags a venue for inappropriate content, incorrect information, or empty venue.
    /// If the venue has been flagged already recently by the address, subsequent flags will be ignored.
    /// </summary>
    /// <param name="id">The ID of the venue to be flagged.</param>
    /// <param name="category">The category of the flag.</param>
    /// <param name="description">Additional description for the flag.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task FlagVenueAsync(string id, FlagCategory category, string description);

    /// <summary>
    /// Gets a venue's image. Returns a default banner image if none exists.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <returns>A task representing the venue's image data as a byte array.</returns>
    Task<byte[]?> GetVenueMediaAsync(string id);

    /// <summary>
    /// Gets many approved venues matching given parameters.
    /// </summary>
    /// <param name="parameters">The search and filter parameters.</param>
    /// <returns>A task returning a collection of filtered venues.</returns>
    Task<IEnumerable<Venue>?> GetVenuesAsync(VenueSearchParameters parameters);

    /// <summary>
    /// Gets specific venue by Id.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="recordView">Whether to record this as a view of the venue by a user in telemetry.</param>
    /// <returns>A task returning the venue details if found.</returns>
    Task<Venue?> GetVenueAsync(string id, bool recordView = true);
}
