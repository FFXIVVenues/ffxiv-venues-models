using FFXIVVenues.SDK;
using NUnit.Framework;

namespace FFXIVVenues.SDK.Tests;

[TestFixture]
public class CacheTests
{
    private VenueCache _cache;
    private ApiConfiguration _config;

    [SetUp]
    public void Setup()
    {
        _config = new ApiConfiguration()
            .WithApplicationName("Test")
            .WithApplicationVersion(1, 0, 0);
        _cache = new VenueCache(_config);
    }

    [TearDown]
    public void TearDown()
    {
        _cache.Dispose();
    }

    [Test]
    public void WithCacheExpiration_SetsExpiration()
    {
        var expiration = TimeSpan.FromHours(1);
        _config.WithCacheExpiration(expiration);
        Assert.That(_config.CacheExpiration, Is.EqualTo(expiration));
    }

    [Test]
    public void Get_WhenDisabled_ReturnsDefault()
    {
        _config.WithCacheEnabled(true);
        _cache.Set("test", "value");
        
        _config.WithCacheEnabled(false);
        var result = _cache.Get<string>("test");
        
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Get_WhenEnabled_ReturnsValue()
    {
        _config.WithCacheEnabled(true);
        _cache.Set("test", "value");
        
        var result = _cache.Get<string>("test");
        
        Assert.That(result, Is.EqualTo("value"));
    }

    [Test]
    public void Set_WhenDisabled_DoesNotSetValue()
    {
        _config.WithCacheEnabled(false);
        _cache.Set("test", "value");
        
        _config.WithCacheEnabled(true); // Temporarily enable to check what's in there
        var result = _cache.Get<string>("test");
        
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Remove_RemovesValue()
    {
        _config.WithCacheEnabled(true);
        _cache.Set("test", "value");
        _cache.Remove("test");
        
        var result = _cache.Get<string>("test");
        
        Assert.That(result, Is.Null);
    }

    [Test]
    public void WithSlidingExpiration_SetsProperty()
    {
        _config.WithSlidingExpiration(true);
        Assert.That(_config.UseSlidingExpiration, Is.True);
    }

    [Test]
    public async Task Get_WithSlidingExpiration_KeepsValueAlive()
    {
        _config.WithCacheEnabled(true)
            .WithCacheExpiration(TimeSpan.FromMilliseconds(500))
            .WithSlidingExpiration(true);
            
        _cache.Set("test", "value");
        
        await Task.Delay(300);
        var result1 = _cache.Get<string>("test");
        Assert.That(result1, Is.EqualTo("value"), "Should still be in cache after 300ms");
        
        await Task.Delay(300);
        var result2 = _cache.Get<string>("test");
        Assert.That(result2, Is.EqualTo("value"), "Should still be in cache after another 300ms because of sliding expiration");
        
        await Task.Delay(600);
        var result3 = _cache.Get<string>("test");
        Assert.That(result3, Is.Null, "Should expire after 500ms of inactivity");
    }

    [Test]
    public async Task Get_WithAbsoluteExpiration_ExpiresRegardless()
    {
        _config.WithCacheEnabled(true)
            .WithCacheExpiration(TimeSpan.FromMilliseconds(500))
            .WithSlidingExpiration(false);
            
        _cache.Set("test", "value");
        
        await Task.Delay(300);
        var result1 = _cache.Get<string>("test");
        Assert.That(result1, Is.EqualTo("value"));
        
        await Task.Delay(300);
        var result2 = _cache.Get<string>("test");
        Assert.That(result2, Is.Null, "Should have expired after 500ms from start despite access");
    }
}
