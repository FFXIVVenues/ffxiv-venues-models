using FFXIVVenues.SDK.v1p0.Models;

namespace FFXIVVenues.SDK.Internal.v1p0.Models;

public static class InternalVenueExtensions
{
    extension(Venue venue)
    {
        public Task UpdateAsync => Task.CompletedTask;
        public Task DeleteAsync => Task.CompletedTask;
        public Task UploadMediaAsync => Task.CompletedTask;
        public Task DeleteMediaAsync => Task.CompletedTask;
        public Task GetApprovalStatusAsync => Task.CompletedTask;
        public Task UpdateApprovalStatusAsync => Task.CompletedTask;
        public Task UpdateAddedDateAsync => Task.CompletedTask;
        public Task UpdateLastModifiedDateAsync => Task.CompletedTask;
        public Task UpdateScheduleOverrideAsync => Task.CompletedTask;
        public Task DeleteScheduleOverrideAsync => Task.CompletedTask;
    }
}
