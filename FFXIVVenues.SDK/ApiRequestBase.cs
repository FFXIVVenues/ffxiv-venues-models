namespace FFXIVVenues.SDK.v1p0;

/// <summary>
/// Base class for API requests.
/// </summary>
public abstract class ApiRequest
{
    /// <summary>
    /// Executes the API request.
    /// </summary>
    public abstract Task ExecuteAsync(CancellationToken cancellationToken = default);
}


/// <summary>
/// Base class for API requests with a result.
/// </summary>
/// <typeparam name="TResult">The type of the result.</typeparam>
public abstract class ApiRequest<TResult>
{

    /// <summary>
    /// Executes the API request and returns the result.
    /// </summary>
    public abstract Task<TResult?> ExecuteAsync(CancellationToken cancellationToken = default);
}
