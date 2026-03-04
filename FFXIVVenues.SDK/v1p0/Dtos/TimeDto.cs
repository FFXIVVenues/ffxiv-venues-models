namespace FFXIVVenues.SDK.v1p0.Dtos;

internal class TimeDto
{
    public ushort Hour { get; set; }
    public ushort Minute { get; set; }
    public string TimeZone { get; set; }
    public bool NextDay { get; set; }
}