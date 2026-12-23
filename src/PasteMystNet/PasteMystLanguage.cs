using System.Drawing;
using System.Text.Json.Serialization;

namespace PasteMystNet;

public class PasteMystLanguage
{
    /// <summary>
    /// Name of the language.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("name")]
    public string Name { get; private set; } = null!;

    /// <summary>
    /// Language mode to be used in the editor.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("mode")]
    public string Mode { get; private set; } = null!;

    /// <summary>
    /// List of mimes used by the language.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("mimes")]
    public IReadOnlyList<string>? Mimes { get; private set; }

    /// <summary>
    /// List of extensions used by the language. The value is <c>null</c> when the language has none.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("ext")]
    public IReadOnlyList<string> Extension { get; private set; } = null!;

    /// <summary>
    /// Color representing the language. The value is <c>null</c> when the language has none.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("color")]
    public string ColorHex { get; private set; } = null!;

    /// <summary>
    /// Color representing the language. The value is <see cref="Color.Empty"/> when the language has none.
    /// </summary>
    public Color Color =>
        string.IsNullOrEmpty(ColorHex) ? Color.Empty : (Color)new ColorConverter().ConvertFromString(ColorHex);
}
