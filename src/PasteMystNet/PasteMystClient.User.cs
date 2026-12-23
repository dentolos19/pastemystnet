using System.Net;

namespace PasteMystNet;

public partial class PasteMystClient
{
    /// <summary>
    /// Checks if a user exists by their username.
    /// </summary>
    public Task<bool> UserExistsAsync(string username)
    {
        return UserExistsAsync(username, CancellationToken.None);
    }

    /// <inheritdoc cref="UserExistsAsync(string)"/>
    public async Task<bool> UserExistsAsync(string username, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"user/{Escape(username)}/exists", cancellationToken)
            .ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;
        await PasteMystUtils.ValidateResponseAsync(response).ConfigureAwait(false);
        return true;
    }

    /// <summary>
    /// Gets a user's information by their username.
    /// </summary>
    public Task<PasteMystUser> GetUserAsync(string username)
    {
        return GetUserAsync(username, CancellationToken.None);
    }

    /// <inheritdoc cref="GetUserAsync(string)"/>
    public Task<PasteMystUser> GetUserAsync(string username, CancellationToken cancellationToken)
    {
        return SendAsync<PasteMystUser>(HttpMethod.Get, $"user/{Escape(username)}", cancellationToken);
    }

    /// <summary>
    /// Gets the current user's information. Requires authorization.
    /// </summary>
    public Task<PasteMystCurrentUser> GetCurrentUserAsync()
    {
        return GetCurrentUserAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetCurrentUserAsync()"/>
    public Task<PasteMystCurrentUser> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        return SendAsync<PasteMystCurrentUser>(HttpMethod.Get, "user/self", cancellationToken);
    }

    /// <summary>
    /// Gets the current user's paste IDs. Requires authorization.
    /// </summary>
    public Task<IReadOnlyList<string>> GetCurrentUserPastesAsync()
    {
        return GetCurrentUserPastesAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="GetCurrentUserPastesAsync()"/>
    public async Task<IReadOnlyList<string>> GetCurrentUserPastesAsync(CancellationToken cancellationToken)
    {
        return await SendAsync<string[]>(HttpMethod.Get, "user/self/pastes", cancellationToken).ConfigureAwait(false);
    }
}
