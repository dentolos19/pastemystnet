using System.Net;
using System.Text;

namespace PasteMystNet.Tests;

/// <summary>
/// Records the request and answers with a fixed response, so no test reaches the live API.
/// </summary>
internal sealed class FakeHandler(string body = "{}", HttpStatusCode status = HttpStatusCode.OK) : HttpMessageHandler
{
    public string? Authorization { get; private set; }
    public string? Content { get; private set; }
    public HttpMethod? Method { get; private set; }
    public string? Url { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        Authorization = request.Headers.TryGetValues("Authorization", out var values) ? values.Single() : null;
        Content = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Method = request.Method;
        Url = request.RequestUri?.AbsoluteUri;
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
            RequestMessage = request
        };
    }
}
