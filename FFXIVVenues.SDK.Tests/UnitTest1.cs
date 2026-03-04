using FFXIVVenues.SDK.v1p0;

namespace FFXIVVenues.SDK.Tests;

public class Tests
{
    private VenuesClient _venueClient;

    [SetUp]
    public void Setup()
    {
        this._venueClient = new VenuesClient(c => 
            c.WithBaseApiUri("https://api.ffxivvenues.com")
            .WithApplicationName("FFXIVVenues.SDK.Tests")
            .WithApplicationVersion(1, 0, 0));
    }

    [Test]
    public async Task Test1()
    {
        var venues = await this._venueClient.GetVenuesAsync();
    }
}