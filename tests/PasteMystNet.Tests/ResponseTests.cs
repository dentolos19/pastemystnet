using System.Drawing;
using System.Net;

namespace PasteMystNet.Tests;

public class ResponseTests
{
    private const string UserJson =
        """
        {
          "_id": "u1",
          "username": "codemyst",
          "avatarUrl": "https://paste.myst.rs/avatar.png",
          "defaultLang": "D",
          "publicProfile": true,
          "supporterLength": 2,
          "contributor": true,
          "stars": ["abc"],
          "serviceIds": { "github": "1" }
        }
        """;

    [Fact]
    public async Task ParsesPaste()
    {
        using var client = CreateClient(Fixtures.PasteJson);

        var paste = await client.GetPasteAsync("abc", TestContext.Current.CancellationToken);

        Assert.Equal("abc", paste.Id);
        Assert.Equal("Title", paste.Title);
        Assert.Equal("1h", paste.ExpiresIn);
        Assert.Equal(3, paste.Stars);
        Assert.True(paste.HasOwner);
        Assert.True(paste.IsPublic);
        Assert.Equal(["one", "two"], paste.Tags);
        Assert.Equal(new Uri("https://paste.myst.rs/abc"), paste.Url);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1708644974).LocalDateTime, paste.CreatedAtTime);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1708648574).LocalDateTime, paste.DeletedAtTime);
        Assert.Equal("Hello", Assert.Single(paste.Pasties).Content);
        Assert.Equal(PasteMystEditType.PastyContent, Assert.Single(paste.Edits).EditType);
    }

    [Fact]
    public async Task ParsesCurrentUser()
    {
        using var client = CreateClient(UserJson);

        var user = await client.GetCurrentUserAsync(TestContext.Current.CancellationToken);

        Assert.Equal("codemyst", user.Username);
        Assert.Equal("D", user.DefaultLanguage);
        Assert.True(user.IsSupporter);
        Assert.Equal(["abc"], user.Stars);
        Assert.Equal("1", user.ServiceIds["github"]);
    }

    [Fact]
    public async Task ParsesLanguage()
    {
        using var client = CreateClient(
            """{ "name": "C#", "mode": "clike", "mimes": ["text/x-csharp"], "ext": ["cs"], "color": "#178600" }"""
        );

        var language = await client.GetLanguageByNameAsync("C#", TestContext.Current.CancellationToken);

        Assert.Equal("C#", language.Name);
        Assert.Equal(["text/x-csharp"], language.Mimes);
        Assert.Equal(["cs"], language.Extension);
        Assert.Equal(Color.FromArgb(0x17, 0x86, 0x00).ToArgb(), language.Color.ToArgb());
    }

    [Fact]
    public async Task ParsesLanguageWithoutColor()
    {
        using var client = CreateClient("""{ "name": "Plain Text", "mode": "null", "mimes": ["text/plain"] }""");

        var language = await client.GetLanguageByNameAsync("Plain Text", TestContext.Current.CancellationToken);

        Assert.Equal(Color.Empty, language.Color);
    }

    [Fact]
    public async Task ParsesActivePastes()
    {
        using var client = CreateClient("""{ "numPastes": 42 }""");

        Assert.Equal(42, await client.GetActivePastesAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(1708648574)]
    [InlineData(4102444800)] // past the 32-bit limit of January 2038
    public async Task ParsesUnixTime(long expected)
    {
        using var client = CreateClient($$"""{ "result": {{expected}} }""");

        Assert.Equal(expected, await client.ExpiresInToUnixTimeAsync(1, PasteMystExpirations.OneHour, TestContext.Current.CancellationToken));
        Assert.Equal(
            DateTimeOffset.FromUnixTimeSeconds(expected).LocalDateTime,
            await client.ExpiresInToDateTimeAsync(1, PasteMystExpirations.OneHour, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ReportsWhetherUserExists()
    {
        using var existing = CreateClient("\"\"");
        using var missing = CreateClient("""{ "statusMessage": "Not Found" }""", HttpStatusCode.NotFound);

        Assert.True(await existing.UserExistsAsync("codemyst", TestContext.Current.CancellationToken));
        Assert.False(await missing.UserExistsAsync("nobody", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UserExistsThrowsOnServerError()
    {
        using var client = CreateClient("{}", HttpStatusCode.InternalServerError);

        await Assert.ThrowsAsync<PasteMystException>(() => client.UserExistsAsync("codemyst", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ThrowsApiError()
    {
        using var client = new PasteMystClient(
            new FakeHandler("""{ "statusMessage": "invalid token." }""", HttpStatusCode.BadRequest),
            "secret-token"
        );

        var exception = await Assert.ThrowsAsync<PasteMystException>(
            () => client.CreatePasteAsync(new PasteMystPasteForm { Title = "Title" }, TestContext.Current.CancellationToken));

        Assert.Equal("invalid token.", exception.Message);
        Assert.Equal(new Uri("https://paste.myst.rs/api/v2/paste"), exception.RequestUrl);
        Assert.Contains("Title", exception.RequestContent);
        Assert.Contains("400", Assert.IsType<HttpRequestException>(exception.InnerException).Message);
        Assert.DoesNotContain("secret-token", exception + exception.RequestContent);
    }

    [Theory]
    [InlineData("<html>Bad Gateway</html>")]
    [InlineData("")]
    [InlineData("[]")]
    [InlineData("""{ "statusMessage": "bad "quote"" }""")] // the API does not escape its messages
    public async Task ThrowsPasteMystExceptionOnUnreadableError(string body)
    {
        using var client = CreateClient(body, HttpStatusCode.BadGateway);

        var exception = await Assert.ThrowsAsync<PasteMystException>(() => client.GetPasteAsync("abc", TestContext.Current.CancellationToken));

        Assert.NotEmpty(exception.Message);
        Assert.Null(exception.RequestContent);
    }

    private static PasteMystClient CreateClient(string body, HttpStatusCode status = HttpStatusCode.OK)
    {
        return new PasteMystClient(new FakeHandler(body, status), null);
    }
}
