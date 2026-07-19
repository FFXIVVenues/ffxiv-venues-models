using FFXIVVenues.SDK.Internal.v1p0.Requests;
using FFXIVVenues.SDK.v1p0;
using FFXIVVenues.SDK.v1p0.Models;

namespace FFXIVVenues.SDK.Internal.v1p0;

/// <summary>
/// Internal entry point for the FFXIV Venues API SDK.
/// Provides additional methods for managing venues that require higher permissions.
/// </summary>
public static class InternalVenueClientExtensions
{
    extension(VenuesClient client)
    {
        /// <summary>
        /// Uploads or updates the image for a venue.
        /// Requires an Authorization Key with Update permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="imageData">The image data to upload.</param>
        /// <param name="contentType">The content type of the image (e.g., "image/png").</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UploadVenueMediaAsync(string id, byte[] imageData, string contentType)
            => new UploadVenueBannerRequest(client, id, imageData, contentType).ExecuteAsync();

        /// <summary>
        /// Deletes the media (banner) associated with a specific venue.
        /// Requires an Authorization Key with Delete permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task DeleteVenueMediaAsync(string id)
            => new DeleteVenueMediaRequest(client, id).ExecuteAsync();

        /// <summary>
        /// Creates or updates a venue.
        /// Requires an Authorization Key with Create permission if new, or Update permission if existing.
        /// </summary>
        /// <param name="id">The Id of the venue. Must match the id given in the venue object.</param>
        /// <param name="venue">The venue object to be updated or created.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpsertVenueAsync(string id, Venue venue)
            => new UpsertVenueRequest(client, venue).ExecuteAsync();

        /// <summary>
        /// Deletes a venue.
        /// Requires an Authorization Key with Delete permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task DeleteVenueAsync(string id)
            => new DeleteVenueRequest(client, id).ExecuteAsync();

        /// <summary>
        /// Gets approval status of a venue.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <returns>A task returning the approval status of the venue.</returns>
        public Task<bool> GetVenueApprovalStatusAsync(string id)
            => new GetVenueApprovalStatusRequest(client, id).ExecuteAsync();

        /// <summary>
        /// Updates approval status of a venue.
        /// Requires an Authorization Key with Approve permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="approved">The approval status to be set.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateVenueApprovalStatusAsync(string id, bool approved)
            => new UpdateVenueApprovalStatusRequest(client, id, approved).ExecuteAsync();

        /// <summary>
        /// Updates the added date of a venue.
        /// Requires an Authorization Key with Approve permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="addedDate">The added date to be set.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateVenueAddedDateAsync(string id, DateTimeOffset addedDate)
            => new UpdateVenueAddedDateRequest(client, id, addedDate).ExecuteAsync();

        /// <summary>
        /// Updates last modified date of a venue.
        /// Requires an Authorization Key with Approve permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="lastModified">The last modified date to be set.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateVenueLastModifiedDateAsync(string id, DateTimeOffset lastModified)
            => new UpdateVenueLastModifiedDateRequest(client, id, lastModified).ExecuteAsync();

        /// <summary>
        /// Adds or update a schedule override for a venue.
        /// Requires an Authorization Key with Update permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="override">The schedule override details.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task UpdateVenueScheduleOverrideAsync(string id, ScheduleOverride @override)
            => new UpdateVenueScheduleOverrideRequest(client, id, @override).ExecuteAsync();

        /// <summary>
        /// Deletes a schedule override for a venue.
        /// Requires an Authorization Key with Update permission.
        /// </summary>
        /// <param name="id">The Id of the venue.</param>
        /// <param name="from">The start time of the override to be deleted.</param>
        /// <param name="to">The end time of the override to be deleted.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public Task DeleteVenueScheduleOverrideAsync(string id, DateTimeOffset from, DateTimeOffset to)
            => new DeleteVenueScheduleOverrideRequest(client, id, from, to).ExecuteAsync();
    }
}
