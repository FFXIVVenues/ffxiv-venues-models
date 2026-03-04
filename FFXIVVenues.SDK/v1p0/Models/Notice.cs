using FFXIVVenues.SDK.v1p0.Dtos;

namespace FFXIVVenues.SDK.v1p0.Models
{
    public class Notice
    {
        internal Notice(NoticeDto dto)
        {
            this.Id = dto.Id;
            this.Start = dto.Start;
            this.End = dto.End;
            this.Type = dto.Type;
            this.Message = dto.Message;
        }

        public Notice() { }
        public string Id { get; set; } = IdHelper.GenerateId(3);
        public DateTimeOffset Start { get; set; }
        public DateTimeOffset End { get; set; }
        public NoticeType Type { get; set; }
        public string Message { get; set; }
        public bool IsNow => this.IsNowInternal();

        private bool IsNowInternal()
        {
            return DateTimeOffset.UtcNow > Start && DateTimeOffset.UtcNow < End;
        }
    }

}
