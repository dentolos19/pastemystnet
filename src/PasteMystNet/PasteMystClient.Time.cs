using System.Globalization;
using System.Text.Json.Nodes;

namespace PasteMystNet;

public partial class PasteMystClient
{
    /// <summary>
    /// Converts an expiration value to a specific time, in unix time, when a paste will expire.
    /// Returns <c>0</c> when unable to parse the value.
    /// </summary>
    public Task<long> ExpiresInToUnixTimeAsync(long createdAt, string expiresIn)
    {
        return ExpiresInToUnixTimeAsync(createdAt, expiresIn, CancellationToken.None);
    }

    /// <inheritdoc cref="ExpiresInToUnixTimeAsync(long, string)"/>
    public async Task<long> ExpiresInToUnixTimeAsync(
        long createdAt,
        string expiresIn,
        CancellationToken cancellationToken
    )
    {
        var json = await SendAsync<JsonObject?>(
            HttpMethod.Get,
            FormattableString.Invariant(
                $"time/expiresInToUnixTime?createdAt={createdAt}&expiresIn={Escape(expiresIn)}"
            ),
            cancellationToken
        ).ConfigureAwait(false);
        return long.TryParse(
            json?["result"]?.ToString(),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var value
        )
            ? value
            : 0;
    }

    /// <summary>
    /// Converts an expiration value to a specific time, in <see cref="DateTime"/>, when a paste will expire.
    /// Returns the Unix epoch when unable to parse the value.
    /// </summary>
    public Task<DateTime> ExpiresInToDateTimeAsync(long createdAt, string expiresIn)
    {
        return ExpiresInToDateTimeAsync(createdAt, expiresIn, CancellationToken.None);
    }

    /// <inheritdoc cref="ExpiresInToDateTimeAsync(long, string)"/>
    public async Task<DateTime> ExpiresInToDateTimeAsync(
        long createdAt,
        string expiresIn,
        CancellationToken cancellationToken
    )
    {
        return PasteMystUtils.ParseUnixTime(
            await ExpiresInToUnixTimeAsync(createdAt, expiresIn, cancellationToken).ConfigureAwait(false)
        );
    }
}
