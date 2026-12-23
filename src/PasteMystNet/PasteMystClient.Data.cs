using System.Globalization;
using System.Text.Json.Nodes;

namespace PasteMystNet;

public partial class PasteMystClient
{
    /// <summary>
    /// Gets the information for a specific language by name.
    /// </summary>
    public Task<PasteMystLanguage> GetLanguageByNameAsync(string name)
    {
        return GetLanguageByNameAsync(name, CancellationToken.None);
    }

    /// <inheritdoc cref="GetLanguageByNameAsync(string)"/>
    public Task<PasteMystLanguage> GetLanguageByNameAsync(string name, CancellationToken cancellationToken)
    {
        return SendAsync<PasteMystLanguage>(
            HttpMethod.Get,
            $"data/language?name={Escape(name)}",
            cancellationToken
        );
    }

    /// <summary>
    /// Gets the information for a specific language by extension.
    /// You don't need to include the leading dot in the extension.
    /// </summary>
    public Task<PasteMystLanguage> GetLanguageByExtensionAsync(string extension)
    {
        return GetLanguageByExtensionAsync(extension, CancellationToken.None);
    }

    /// <inheritdoc cref="GetLanguageByExtensionAsync(string)"/>
    public Task<PasteMystLanguage> GetLanguageByExtensionAsync(string extension, CancellationToken cancellationToken)
    {
        return SendAsync<PasteMystLanguage>(
            HttpMethod.Get,
            $"data/languageExt?extension={Escape(extension)}",
            cancellationToken
        );
    }

    /// <summary>
    /// Gets the number of currently active pastes.
    /// Returns <c>0</c> when unable to parse the value.
    /// </summary>
    public Task<int> GetActivePastesAsync()
    {
        return GetActivePastesAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetActivePastesAsync()"/>
    public async Task<int> GetActivePastesAsync(CancellationToken cancellationToken)
    {
        var json = await SendAsync<JsonObject?>(HttpMethod.Get, "data/numPastes", cancellationToken)
            .ConfigureAwait(false);
        return int.TryParse(
            json?["numPastes"]?.ToString(),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var value
        )
            ? value
            : 0;
    }
}
