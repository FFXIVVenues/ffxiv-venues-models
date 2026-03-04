using FFXIVVenues.SDK.v1p0.Dtos;

namespace FFXIVVenues.SDK.v1p0.Models;

public class Time
{
    internal Time(TimeDto dto)
    {
        this._hour = dto.Hour;
        this._minute = dto.Minute;
        this.TimeZone = dto.TimeZone;
        this.NextDay = dto.NextDay;
    }

    public Time() { }
    private ushort _hour;
    private ushort _minute;

    public ushort Hour { get => _hour; set { if (value < 0 || value > 23) throw new ArgumentOutOfRangeException(nameof(Hour), $"Hour must be set to an integer between 0 and 23 (inclusive)."); _hour = value; } }
    public ushort Minute { get => _minute; set { if (value < 0 || value > 59) throw new ArgumentOutOfRangeException(nameof(Minute), $"Minute must be set to an integer between 0 and 59 (inclusive)."); _minute = value; } }
    // todo: move this to Opening
    public string TimeZone { get; set; } = TimeZoneInfo.Utc.Id;
    public bool NextDay { get; set; }

    public bool IsLaterThan(ushort hour, ushort minute) =>
        _hour > hour || (_hour == hour && _minute > minute);
}