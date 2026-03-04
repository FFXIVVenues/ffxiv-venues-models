namespace FFXIVVenues.SDK.v1p0;

/// <summary>
/// Base class for V1 API requests.
/// </summary>
public abstract class V1ApiRequest() : ApiRequest;

/// <summary>
/// Base class for V1 API requests with a result.
/// </summary>
/// <typeparam name="TResult">The type of the result.</typeparam>
public abstract class V1ApiRequest<TResult>() : ApiRequest<TResult>;
