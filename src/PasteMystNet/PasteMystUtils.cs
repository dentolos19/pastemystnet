using System.Text.Json;
using System.Text.Json.Nodes;

namespace PasteMystNet;

internal static class PasteMystUtils
{
    public static DateTime ParseUnixTime(long time)
    {
        return DateTimeOffset.FromUnixTimeSeconds(time).DateTime.ToLocalTime();
    }

    public static async Task ValidateResponseAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;
        // Some runtimes dispose the content in EnsureSuccessStatusCode, so read it first.
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var requestContent = default(string);
        if (response.RequestMessage.Content is not null)
            requestContent = await response.RequestMessage.Content.ReadAsStringAsync().ConfigureAwait(false);
        try
        {
            response.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException requestException)
        {
            throw new PasteMystException(
                ParseErrorMessage(body) ?? "Unknown error. Please check the inner exception.",
                requestException,
                response.RequestMessage.RequestUri,
                requestContent
            );
        }
    }

    private static string? ParseErrorMessage(string body)
    {
        try
        {
            return JsonNode.Parse(body) is JsonObject json ? json["statusMessage"]?.ToString() : null;
        }
        catch (JsonException)
        {
            // The API does not escape its messages, and a proxy can answer with HTML.
            return null;
        }
    }
}
