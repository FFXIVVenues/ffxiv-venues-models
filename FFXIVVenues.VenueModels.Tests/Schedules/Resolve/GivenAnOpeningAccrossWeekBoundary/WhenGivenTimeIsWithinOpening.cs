using System;
using FFXIVVenues.Tests.Helpers;
using NUnit.Framework;

namespace FFXIVVenues.Tests.Schedules.Resolve.GivenAnOpeningAccrossWeekBoundary;

public class WhenGivenTimeIsWithinOpening
{
    [Test]
     [TestCase(DayOfWeek.Sunday, 22, 0)]
     [TestCase(DayOfWeek.Sunday, 22, 30)]
     [TestCase(DayOfWeek.Monday, 0, 59)]
     public void ThenResolveReturnsOpenTrue(DayOfWeek day, int hour, int minute)
     {
         // Arrange
         var model = new Schedule
         {
             Day = Day.Sunday,
             Start = new Time
             {
                 Hour = 22,
                 Minute = 0,
                 NextDay = false,
                 TimeZone = "Eastern Standard Time"
             },
             End = new Time
             {
                 Hour = 1,
                 Minute = 0,
                 NextDay = true,
                 TimeZone = "Eastern Standard Time"
             }
         };
             
         var at = DateOffsetGenerator.GetDate(day, hour, minute);
     
         // Act
         var result = model.Resolve(at).IsAt(at);
             
         // Assert
         Assert.IsTrue(result, $"Expected the venue to be open on {day} at {hour}:{minute}, but it was closed.");
     }
}
