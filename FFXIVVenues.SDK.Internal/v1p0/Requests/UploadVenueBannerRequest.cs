using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Internal.v1p0.Requests;

/// <summary>
/// Uploads or updates the image for a venue.
/// This endpoint requires an Authorization Key with Update permission.
/// </summary>
/// <param name="client">The Venues client.</param>
/// <param name="id">The Id of the venue.</param>
/// <param name="imageData">The image data to upload.</param>
/// <param name="contentType">The content type of the image (e.g., "image/png").</param>
public class UploadVenueBannerRequest(VenuesClient client, string id, byte[] imageData, string contentType) : V1ApiRequest
{
    /// <summary>
    /// Gets the Id of the venue.
    /// </summary>
    public string Id { get; init; } = id;

    /// <summary>
    /// Gets the image data to upload.
    /// </summary>
    public byte[] ImageData { get; init; } = imageData;

    /// <summary>
    /// Gets the content type of the image.
    /// </summary>
    public string ContentType { get; init; } = contentType;

    /// <inheritdoc />
    public override async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        using var content = new System.Net.Http.ByteArrayContent(ImageData);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(ContentType);
        var response = await client.HttpClient.PutAsync($"/v1.0/venue/{Id}/media", content, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}
