namespace FFXIVVenues.SDK;

/// <summary>
/// Configuration for the FFXIV Venues API client.
/// </summary>
public class ApiConfiguration
{
    /// <summary>
    /// Gets the base URI of the API.
    /// </summary>
    public string BaseApiUri { get; internal set; } = "https://api.ffxivvenues.com";

    /// <summary>
    /// Gets or sets the authorization key for the API.
    /// </summary>
    public string? AuthorizationKey { get; internal set; }
    
    /// <summary>
    /// Get or sets the name of the application that's using this SDK.
    /// This is used as the User Agent in all requests to the FFXIV Venues API.
    /// </summary>
    public string? ApplicationName { get; internal set; }
   
    /// <summary>
    /// Gets or sets the version of the application that's using this SDK.
    /// This is used as the User Agent in all requests to the FFXIV Venues API.
    /// </summary>
    public ApiVersion? ApplicationVersion { get; internal set; }

    /// <summary>
    /// Gets or sets whether memory caching is enabled.
    /// </summary>
    public bool CacheEnabled { get; internal set; } = false;

    /// <summary>
    /// Gets or sets the absolute expiration time for the cache.
    /// </summary>
    public TimeSpan CacheExpiration { get; internal set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Gets or sets whether to use sliding expiration for the cache.
    /// </summary>
    public bool UseSlidingExpiration { get; internal set; } = false;

    /// <summary>
    /// Gets or sets the maximum number of retry attempts for transient HTTP failures.
    /// Set to 0 to disable retries.
    /// </summary>
    public int MaxRetries { get; internal set; } = 3;

    /// <summary>
    /// Gets or sets the base delay between retries. The actual delay is exponential:
    /// base * 2^attempt (e.g. 500ms, 1s, 2s, 4s).
    /// </summary>
    public TimeSpan RetryBaseDelay { get; internal set; } = TimeSpan.FromMilliseconds(500);
}

public record ApiVersion(int Major, int Minor, int Patch)
{
    public override string ToString() => $"{Major}.{Minor}.{Patch}";
}

public class ConfigurationException() : Exception("Application name and version must be set") {}

/// <summary>
/// Extension methods for configuring the API client.
/// </summary>
public static class ApiConfigurationExtensions
{
    /// <summary>
    /// Sets the base API URI.
    /// </summary>
    /// <param name="configuration">The configuration to update.</param>
    /// <param name="uri">The base URI to set.</param>
    /// <returns>The updated configuration.</returns>
    public static ApiConfiguration WithBaseApiUri(this ApiConfiguration configuration, string uri)
    {
        configuration.BaseApiUri = uri;
        return configuration;
    }

    /// <summary>
    /// Sets the authorization key for the API.
    /// </summary>
    /// <param name="configuration">The configuration to update.</param>
    /// <param name="key">The authorization key to set.</param>
    /// <returns>The updated configuration.</returns>
    public static ApiConfiguration WithAuthorizationKey(this ApiConfiguration configuration, string key)
    {
        configuration.AuthorizationKey = key;
        return configuration;
    }

    /// <summary>
    /// Sets the name of the application that's using this SDK.
    /// This is used as the User Agent in all requests to the FFXIV Venues API.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="name">The application name</param>
    /// <returns></returns>
    public static ApiConfiguration WithApplicationName(this ApiConfiguration configuration, string name)
    {
        configuration.ApplicationName = name;
        return configuration;
    }

    /// <summary>
    /// Sets the version of the application that's using this SDK.
    /// This is used as the User Agent in all requests to the FFXIV Venues API.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="major">The application major version</param>
    /// <param name="minor">The application minor version</param>
    /// <param name="patch">The application patch version</param>
    /// <returns></returns>
    public static ApiConfiguration WithApplicationVersion(this ApiConfiguration configuration, int major, int minor,
        int patch)
    {
        configuration.ApplicationVersion = new ApiVersion(major, minor, patch);
        return configuration;  
    }

    /// <summary>
    /// Sets the version of the application that's using this SDK.
    /// This is used as the User Agent in all requests to the FFXIV Venues API.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="version">The application version</param>
    /// <returns></returns>
    public static ApiConfiguration WithApplicationVersion(this ApiConfiguration configuration, ApiVersion version)
    {
        configuration.ApplicationVersion = version;
        return configuration;   
    }

    /// <summary>
    /// Enables or disables memory caching.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="enabled">Whether caching is enabled</param>
    /// <returns></returns>
    public static ApiConfiguration WithCacheEnabled(this ApiConfiguration configuration, bool enabled)
    {
        configuration.CacheEnabled = enabled;
        return configuration;
    }

    /// <summary>
    /// Sets the absolute expiration time for the cache.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="expiration">The cache expiration time</param>
    /// <returns></returns>
    public static ApiConfiguration WithCacheExpiration(this ApiConfiguration configuration, TimeSpan expiration)
    {
        configuration.CacheExpiration = expiration;
        return configuration;
    }

    /// <summary>
    /// Enables or disables sliding expiration for the cache.
    /// If false, absolute expiration relative to now is used.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="enabled">Whether to use sliding expiration</param>
    /// <returns></returns>
    public static ApiConfiguration WithSlidingExpiration(this ApiConfiguration configuration, bool enabled)
    {
        configuration.UseSlidingExpiration = enabled;
        return configuration;
    }

    /// <summary>
    /// Sets the maximum number of retry attempts for transient HTTP failures.
    /// Set to 0 to disable retries.
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="maxRetries">The maximum number of retries</param>
    /// <returns></returns>
    public static ApiConfiguration WithMaxRetries(this ApiConfiguration configuration, int maxRetries)
    {
        configuration.MaxRetries = maxRetries;
        return configuration;
    }

    /// <summary>
    /// Sets the base delay between retries. The actual delay is exponential:
    /// base * 2^attempt (e.g. 500ms, 1s, 2s, 4s).
    /// </summary>
    /// <param name="configuration"></param>
    /// <param name="baseDelay">The base delay between retries</param>
    /// <returns></returns>
    public static ApiConfiguration WithRetryBaseDelay(this ApiConfiguration configuration, TimeSpan baseDelay)
    {
        configuration.RetryBaseDelay = baseDelay;
        return configuration;
    }
}
