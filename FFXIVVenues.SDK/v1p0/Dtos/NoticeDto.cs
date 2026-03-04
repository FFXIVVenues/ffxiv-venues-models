using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK.v1p0.Dtos;

internal class NoticeDto
{
    public string Id { get; set; }
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
    public NoticeType Type { get; set; }
    public string Message { get; set; }
}