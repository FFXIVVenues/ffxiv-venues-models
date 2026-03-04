namespace FFXIVVenues.SDK.v1p0.Dtos;

/// <summary>
/// Specifies the category of a venue flag.
/// </summary>
public enum FlagCategory
{
    /// <summary>
    /// The venue is empty.
    /// </summary>
    VenueEmpty,

    /// <summary>
    /// Information about the venue is incorrect.
    /// </summary>
    IncorrectInformation,

    /// <summary>
    /// The venue contains inappropriate content.
    /// </summary>
    InappropriateContent
}