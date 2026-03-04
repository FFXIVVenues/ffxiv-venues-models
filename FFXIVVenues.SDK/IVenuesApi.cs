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
    Task<byte[]> GetVenueMediaAsync(string id);

    /// <summary>
    /// Uploads or updates the image for a venue.
    /// Requires an Authorization Key with Update permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="imageData">The image data to upload.</param>
    /// <param name="contentType">The content type of the image (e.g., "image/png").</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UploadVenueMediaAsync(string id, byte[] imageData, string contentType);

    /// <summary>
    /// Deletes the media (banner) associated with a specific venue.
    /// Requires an Authorization Key with Delete permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteVenueMediaAsync(string id);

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

    /// <summary>
    /// Creates or updates a venue.
    /// Requires an Authorization Key with Create permission if new, or Update permission if existing.
    /// </summary>
    /// <param name="id">The Id of the venue. Must match the id given in the venue object.</param>
    /// <param name="venue">The venue object to be updated or created.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpsertVenueAsync(string id, Venue venue);

    /// <summary>
    /// Deletes a venue.
    /// Requires an Authorization Key with Delete permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteVenueAsync(string id);

    /// <summary>
    /// Gets approval status of a venue.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <returns>A task returning the approval status of the venue.</returns>
    Task<bool> GetVenueApprovalStatusAsync(string id);

    /// <summary>
    /// Updates approval status of a venue.
    /// Requires an Authorization Key with Approve permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="approved">The approval status to be set.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateVenueApprovalStatusAsync(string id, bool approved);

    /// <summary>
    /// Updates the added date of a venue.
    /// Requires an Authorization Key with Approve permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="addedDate">The added date to be set.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateVenueAddedDateAsync(string id, DateTimeOffset addedDate);

    /// <summary>
    /// Updates last modified date of a venue.
    /// Requires an Authorization Key with Approve permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="lastModified">The last modified date to be set.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateVenueLastModifiedDateAsync(string id, DateTimeOffset lastModified);

    /// <summary>
    /// Adds or update a schedule override for a venue.
    /// Requires an Authorization Key with Update permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="override">The schedule override details.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateVenueScheduleOverrideAsync(string id, ScheduleOverride @override);

    /// <summary>
    /// Deletes a schedule override for a venue.
    /// Requires an Authorization Key with Update permission.
    /// </summary>
    /// <param name="id">The Id of the venue.</param>
    /// <param name="from">The start time of the override to be deleted.</param>
    /// <param name="to">The end time of the override to be deleted.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task DeleteVenueScheduleOverrideAsync(string id, DateTimeOffset from, DateTimeOffset to);
    
}
