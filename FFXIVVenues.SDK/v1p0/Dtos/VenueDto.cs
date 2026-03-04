namespace FFXIVVenues.SDK.v1p0.Dtos;

internal class VenueDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public Uri? BannerUri { get; set; }
    public DateTimeOffset Added { get; set; }
    public List<string> Description { get; set; }
    public LocationDto Location { get; set; }
    public Uri Website { get; set; }
    public Uri Discord { get; set; }
    public bool OpenHouse { get; set; }
    public bool Sfw { get; set; }
    public List<ScheduleDto> Schedule { get; set; }
    public List<ScheduleOverrideDto> ScheduleOverrides { get; set; }
    public List<NoticeDto> Notices { get; set; }
    public List<string> Managers { get; set; }
    public List<string> Tags { get; set; }
    public bool Approved { get; set; }
    public DateTimeOffset? LastModified { get; set; }
    public string MareCode { get; set; }
    public string MarePassword { get; set; }
}