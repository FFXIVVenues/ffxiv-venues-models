using FFXIVVenues.SDK.v1p0;
using FFXIVVenues.SDK.v1p0.Models;
using FFXIVVenues.VenueModels;
using NUnit.Framework;

namespace FFXIVVenues.SDK.Tests;

[TestFixture]
public class ConvenienceTests
{
    private VenuesClient _client;

    [SetUp]
    public void Setup()
    {
        _client = new VenuesClient(c => 
            c.WithApplicationName("Test")
            .WithApplicationVersion(1, 0, 0));
    }

    [Test]
    public void Venue_ConvenienceMethods_AreAssigned()
    {
        var venue = new Venue { Id = "test-id" };
        _client.Attach(venue);

        Assert.That(venue.UpdateAsync, Is.Not.Null);
        Assert.That(venue.DeleteAsync, Is.Not.Null);
        Assert.That(venue.GetMediaAsync, Is.Not.Null);
        Assert.That(venue.UploadMediaAsync, Is.Not.Null);
        Assert.That(venue.DeleteMediaAsync, Is.Not.Null);
        Assert.That(venue.GetApprovalStatusAsync, Is.Not.Null);
        Assert.That(venue.UpdateApprovalStatusAsync, Is.Not.Null);
        Assert.That(venue.UpdateAddedDateAsync, Is.Not.Null);
        Assert.That(venue.UpdateLastModifiedDateAsync, Is.Not.Null);
        Assert.That(venue.UpdateScheduleOverrideAsync, Is.Not.Null);
        Assert.That(venue.DeleteScheduleOverrideAsync, Is.Not.Null);
        Assert.That(venue.FlagAsync, Is.Not.Null);
    }

    [Test]
    public void ScheduleOverride_ConvenienceMethods_AreAssigned()
    {
        var venue = new Venue { Id = "test-id" };
        var ovr = new ScheduleOverride { Start = DateTimeOffset.Now, End = DateTimeOffset.Now.AddHours(1) };
        venue.ScheduleOverrides.Add(ovr);
        
        _client.Attach(venue);

        Assert.That(ovr.UpdateAsync, Is.Not.Null);
        Assert.That(ovr.DeleteAsync, Is.Not.Null);
    }
}
