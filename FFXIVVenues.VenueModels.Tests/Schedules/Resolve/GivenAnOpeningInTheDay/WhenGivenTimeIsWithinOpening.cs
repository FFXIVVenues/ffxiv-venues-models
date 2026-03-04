using System;
using FFXIVVenues.Tests.Helpers;
using NUnit.Framework;

namespace FFXIVVenues.Tests.Schedules.Resolve.GivenAnOpeningInTheDay;

public class WhenGivenTimeIsWithinOpening
{
        
    [Test]
    [TestCase(DayOfWeek.Wednesday, 18, 0)]
    [TestCase(DayOfWeek.Wednesday, 18, 30)]
    [TestCase(DayOfWeek.Wednesday, 20, 59)]
    public void ThenResolveReturnsOpenTrue(DayOfWeek day, int hour, int minute)
    {
        var model = new Schedule
        {
            Day = Day.Wednesday,
            Start = new Time
            {
                Hour = 18,
                Minute = 0,
                NextDay = false,
                TimeZone = "Eastern Standard Time"
            },
            End = new Time
            {
                Hour = 21,
                Minute = 0,
                NextDay = false,
                TimeZone = "Eastern Standard Time"
            }
        };

        var at = DateOffsetGenerator.GetDate(day, hour, minute);
        var result = model.Resolve(at).IsAt(at);
            
        Assert.IsTrue(result);
    }
}
