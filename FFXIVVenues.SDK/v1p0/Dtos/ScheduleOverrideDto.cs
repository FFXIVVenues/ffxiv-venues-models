namespace FFXIVVenues.SDK.v1p0.Dtos;

internal class ScheduleOverrideDto
{
    public bool Open { get; set; }
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
}