using System;
using FFXIVVenues.Tests.Helpers;
using NUnit.Framework;

namespace FFXIVVenues.Tests.Schedules.Resolve.GivenAnOpeningWithWeeklyIntervalOf2OrMore;

public class WhenNextOccurenceIsLater
{

    [Test]
    public void ThenResolveReturnsLater()
    {
        var at = DateOffsetGenerator.GetDate(DayOfWeek.Wednesday, 22, 0);
        var model = new Schedule
        {
            Day = Day.Friday,
            Commencing = at.AddDays(-12),
            Interval = new Interval { IntervalType = IntervalType.EveryXWeeks, IntervalArgument = 2 },
            Start = new Time { Hour = 22, Minute = 0, NextDay = false, TimeZone = "Eastern Standard Time" },
            End = new Time { Hour = 1, Minute = 0, NextDay = true, TimeZone = "Eastern Standard Time" }
        };
            
        var result = model.Resolve(at);
            
        Assert.AreEqual(at.AddDays(2), result.Start, "The resulting start date is not as expected.");
        Assert.AreEqual(at.AddDays(2).AddHours(3), result.End, "The resulting end date is not as expected.");
    }

}
