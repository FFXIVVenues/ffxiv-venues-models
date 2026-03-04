using System;
using NUnit.Framework;

namespace FFXIVVenues.Tests.Venues.Resolve;

public class GivenAVenueWithNoOpeningsOrOverrides
{
    [Test]
    public void ThenResolveReturnsNull()
    {
        // Arrange
        var venue = new Venue();
      
        // Act
        var result = venue.Resolve(DateTimeOffset.UtcNow);

        // Assert
        Assert.IsNull(result);
    }
}
