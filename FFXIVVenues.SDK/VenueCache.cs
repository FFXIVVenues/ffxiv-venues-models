using Microsoft.Extensions.Caching.Memory;

namespace FFXIVVenues.SDK;

/// <summary>
/// A memory cache for API requests.
/// </summary>
/// <param name="configuration">The API configuration.</param>
public class VenueCache(ApiConfiguration configuration) : IDisposable
{
    private readonly IMemoryCache _memoryCache = new MemoryCache(new MemoryCacheOptions());

    /// <summary>
    /// Gets a value from the cache.
    /// </summary>
    /// <param name="key">The key of the value to get.</param>
    /// <typeparam name="T">The type of the value to get.</typeparam>
    /// <returns>The value from the cache, or default if not found or caching is disabled.</returns>
    public T? Get<T>(string key)
    {
        if (!configuration.CacheEnabled)
            return default;

        return _memoryCache.Get<T>(key);
    }

    /// <summary>
    /// Sets a value in the cache.
    /// </summary>
    /// <param name="key">The key of the value to set.</param>
    /// <param name="value">The value to set.</param>
    /// <typeparam name="T">The type of the value to set.</typeparam>
    public void Set<T>(string key, T value)
    {
        if (!configuration.CacheEnabled)
            return;

        var options = new MemoryCacheEntryOptions();
        if (configuration.UseSlidingExpiration)
            options.SlidingExpiration = configuration.CacheExpiration;
        else
            options.AbsoluteExpirationRelativeToNow = configuration.CacheExpiration;

        _memoryCache.Set(key, value, options);
    }

    /// <summary>
    /// Removes a value from the cache.
    /// </summary>
    /// <param name="key">The key of the value to remove.</param>
    public void Remove(string key)
    {
        _memoryCache.Remove(key);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _memoryCache.Dispose();
    }
}
