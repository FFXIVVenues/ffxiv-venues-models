namespace FFXIVVenues.SDK.v1p0.Models;

/// <summary>
/// Parameters for searching venues.
/// </summary>
public class VenueSearchParameters
{
    /// <summary>
    /// Gets or sets the search query string.
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Gets or sets the manager filter.
    /// </summary>
    public string? Manager { get; set; }

    /// <summary>
    /// Gets or sets the data center filter.
    /// </summary>
    public string? DataCenter { get; set; }

    /// <summary>
    /// Gets or sets the world filter.
    /// </summary>
    public string? World { get; set; }

    /// <summary>
    /// Gets or sets the tags filter (comma separated).
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to filter by venues having a banner.
    /// </summary>
    public bool? HasBanner { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to filter by approval status.
    /// </summary>
    public bool? Approved { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to filter by currently open venues.
    /// </summary>
    public bool? Open { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to filter by venues open within the next week.
    /// </summary>
    public bool? WithinWeek { get; set; }
}
