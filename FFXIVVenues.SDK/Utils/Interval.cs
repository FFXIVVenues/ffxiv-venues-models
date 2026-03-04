using FFXIVVenues.SDK.v1p0.Dtos;

namespace FFXIVVenues.VenueModels;

public class Interval
{
    internal Interval(IntervalDto dto)
    {
        this.IntervalType = dto.IntervalType;
        this.IntervalArgument = dto.IntervalArgument;
    }

    public Interval() { }
    public IntervalType IntervalType { get; set; }
    public int IntervalArgument { get; set; } = 1;
}

public enum IntervalType
{
    EveryXWeeks = 0,
    EveryXthDayOfTheMonth = 1, 
}