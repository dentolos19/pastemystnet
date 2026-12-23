using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace PasteMystNet;

public partial class PasteMystClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public PasteMystClient(string? token = null) : this(new HttpClientHandler(), token)
    {
        // empty
    }

    internal PasteMystClient(HttpMessageHandler handler, string? token)
    {
        _httpClient = new HttpClient(handler);
        _httpClient.BaseAddress = new Uri("https://paste.myst.rs/api/v2/");
        if (!string.IsNullOrEmpty(token))
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", token);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private static string Escape(string? value)
    {
        return Uri.EscapeDataString(value ?? string.Empty);
    }

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string path,
        CancellationToken cancellationToken,
        JsonNode? content = null
    )
    {
        return JsonSerializer.Deserialize<T>(
            await SendAsync(method, path, cancellationToken, content).ConfigureAwait(false)
        )!;
    }

    private async Task<string> SendAsync(
        HttpMethod method,
        string path,
        CancellationToken cancellationToken,
        JsonNode? content = null
    )
    {
        using var request = new HttpRequestMessage(method, path);
        if (content is not null)
            request.Content = new StringContent(content.ToString(), Encoding.UTF8, "application/json");
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await PasteMystUtils.ValidateResponseAsync(response).ConfigureAwait(false);
        return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
    }
}
