using System.Net;

namespace FFXIVVenues.SDK;

/// <summary>
/// A wrapper around <see cref="HttpClient"/> that provides automatic retry
/// with exponential backoff for transient HTTP failures.
/// </summary>
internal class ResilientHttpClient(HttpClient httpClient, ApiConfiguration configuration)
{
    private static readonly HashSet<HttpStatusCode> TransientStatusCodes =
    [
        HttpStatusCode.RequestTimeout,
        HttpStatusCode.TooManyRequests,
        HttpStatusCode.InternalServerError,
        HttpStatusCode.BadGateway,
        HttpStatusCode.ServiceUnavailable,
        HttpStatusCode.GatewayTimeout
    ];

    public HttpClient InnerClient => httpClient;

    public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
        => ExecuteWithRetryAsync(() => CloneRequest(request), cancellationToken);

    public Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken = default)
        => ExecuteWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Get, requestUri), cancellationToken);

    public Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default)
        => ExecuteWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Post, requestUri) { Content = content }, cancellationToken);

    public Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content, CancellationToken cancellationToken = default)
        => ExecuteWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Put, requestUri) { Content = content }, cancellationToken);

    public Task<HttpResponseMessage> DeleteAsync(string requestUri, CancellationToken cancellationToken = default)
        => ExecuteWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Delete, requestUri), cancellationToken);

    private async Task<HttpResponseMessage> ExecuteWithRetryAsync(
        Func<HttpRequestMessage> requestFactory, CancellationToken cancellationToken)
    {
        var maxRetries = configuration.MaxRetries;
        var baseDelay = configuration.RetryBaseDelay;

        for (var attempt = 0; ; attempt++)
        {
            using var request = requestFactory();
            HttpResponseMessage? response = null;
            try
            {
                response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

                if (!IsTransient(response) || attempt >= maxRetries)
                    return response;
            }
            catch (HttpRequestException) when (attempt < maxRetries)
            {
                // Transient network error, will retry.
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested && attempt < maxRetries)
            {
                // HttpClient timeout (not user cancellation), will retry.
            }

            var delay = baseDelay * (1 << attempt); // Exponential: base * 2^attempt
            response?.Dispose();
            await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
        }
    }

    private static bool IsTransient(HttpResponseMessage response)
        => TransientStatusCodes.Contains(response.StatusCode);

    private static HttpRequestMessage CloneRequest(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri)
        {
            Content = original.Content,
            Version = original.Version
        };
        foreach (var header in original.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return clone;
    }
}
