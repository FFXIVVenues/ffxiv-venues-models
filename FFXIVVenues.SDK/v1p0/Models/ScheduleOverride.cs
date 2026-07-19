using FFXIVVenues.SDK.v1p0.Dtos;

namespace FFXIVVenues.SDK.v1p0.Models
{
    public partial class ScheduleOverride
    {
        internal ScheduleOverride(ScheduleOverrideDto dto)
        {
            this.Open = dto.Open;
            this.Start = dto.Start;
            this.End = dto.End;
        }

        public ScheduleOverride() { }

        public bool Open { get; set; }
        public DateTimeOffset Start { get; set; }
        public DateTimeOffset End { get; set; }
        public bool IsNow => this.IsNowInternal();

        private bool IsNowInternal()
        {
            return DateTimeOffset.UtcNow > Start.ToUniversalTime() && DateTimeOffset.UtcNow < End.ToUniversalTime();
        }
    }

}
