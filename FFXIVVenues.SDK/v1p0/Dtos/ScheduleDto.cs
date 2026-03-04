using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;

namespace FFXIVVenues.SDK.v1p0.Dtos;

internal class ScheduleDto
{
    public DateTimeOffset? Commencing { get; set; }
    public Day Day { get; set; }
    public TimeDto Start { get; set; }
    public TimeDto End { get; set; }
    public IntervalDto Interval { get; set; }
    public LocationDto Location { get; set; }
}