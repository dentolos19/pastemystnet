using System.Text.Json;
using System.Text.Json.Nodes;

namespace PasteMystNet.Tests;

public class RequestTests
{
    private const string BaseUrl = "https://paste.myst.rs/api/v2/";

    public static TheoryData<string, Func<PasteMystClient, Task>, string, string> Endpoints => new()
    {
        { "GetPaste", client => client.GetPasteAsync("abc"), "GET", "paste/abc" },
        { "DeletePaste", client => client.DeletePasteAsync("abc"), "DELETE", "paste/abc" },
        { "GetUser", client => client.GetUserAsync("codemyst"), "GET", "user/codemyst" },
        { "UserExists", client => client.UserExistsAsync("codemyst"), "GET", "user/codemyst/exists" },
        { "GetCurrentUser", client => client.GetCurrentUserAsync(), "GET", "user/self" },
        { "GetActivePastes", client => client.GetActivePastesAsync(), "GET", "data/numPastes" },
        { "GetLanguageByName", client => client.GetLanguageByNameAsync("C#"), "GET", "data/language?name=C%23" },
        {
            "GetLanguageByExtension", client => client.GetLanguageByExtensionAsync("c++&x=#"), "GET",
            "data/languageExt?extension=c%2B%2B%26x%3D%23"
        },
        {
            "ExpiresInToUnixTime", client => client.ExpiresInToUnixTimeAsync(5, "1h&createdAt=9"), "GET",
            "time/expiresInToUnixTime?createdAt=5&expiresIn=1h%26createdAt%3D9"
        },
        { "GetPasteEscaped", client => client.GetPasteAsync("../user/self?a#b"), "GET", "paste/..%2Fuser%2Fself%3Fa%23b" },
        { "DeletePasteEscaped", client => client.DeletePasteAsync("a/../b"), "DELETE", "paste/a%2F..%2Fb" },
        { "GetUserEscaped", client => client.GetUserAsync("self/pastes"), "GET", "user/self%2Fpastes" },
        { "UserExistsEscaped", client => client.UserExistsAsync("a?b"), "GET", "user/a%3Fb/exists" }
    };

    [Theory]
    [MemberData(nameof(Endpoints), DisableDiscoveryEnumeration = true)]
    public async Task BuildsRequest(string name, Func<PasteMystClient, Task> call, string method, string path)
    {
        var handler = new FakeHandler();
        using var client = new PasteMystClient(handler, null);

        await call(client);

        Assert.NotEmpty(name);
        Assert.Equal(method, handler.Method?.Method);
        Assert.Equal(BaseUrl + path, handler.Url);
    }

    [Theory]
    [InlineData("token+/=", "token+/=")]
    [InlineData("", null)]
    [InlineData(null, null)]
    public async Task SendsToken(string? token, string? expected)
    {
        var handler = new FakeHandler("[]");
        using var client = new PasteMystClient(handler, token);

        await client.GetCurrentUserPastesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "user/self/pastes", handler.Url);
        Assert.Equal(expected, handler.Authorization);
    }

    public static TheoryData<string, Func<PasteMystClient, CancellationToken, Task>> CancelableCalls => new()
    {
        { "CreatePaste", (client, token) => client.CreatePasteAsync(new PasteMystPasteForm(), token) },
        { "DeletePaste", (client, token) => client.DeletePasteAsync("abc", token) },
        { "EditPaste", (client, token) => client.EditPasteAsync(new PasteMystEditForm(Fixtures.Paste()), token) },
        { "ExpiresInToDateTime", (client, token) => client.ExpiresInToDateTimeAsync(1, "1h", token) },
        { "ExpiresInToUnixTime", (client, token) => client.ExpiresInToUnixTimeAsync(1, "1h", token) },
        { "GetActivePastes", (client, token) => client.GetActivePastesAsync(token) },
        { "GetCurrentUser", (client, token) => client.GetCurrentUserAsync(token) },
        { "GetCurrentUserPastes", (client, token) => client.GetCurrentUserPastesAsync(token) },
        { "GetLanguageByExtension", (client, token) => client.GetLanguageByExtensionAsync("cs", token) },
        { "GetLanguageByName", (client, token) => client.GetLanguageByNameAsync("C#", token) },
        { "GetPaste", (client, token) => client.GetPasteAsync("abc", token) },
        { "GetUser", (client, token) => client.GetUserAsync("codemyst", token) },
        { "UserExists", (client, token) => client.UserExistsAsync("codemyst", token) }
    };

    [Theory]
    [MemberData(nameof(CancelableCalls), DisableDiscoveryEnumeration = true)]
    public async Task HonorsCancellation(string name, Func<PasteMystClient, CancellationToken, Task> call)
    {
        var handler = new FakeHandler();
        using var client = new PasteMystClient(handler, null);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call(client, new CancellationToken(true)));

        Assert.NotEmpty(name);
        Assert.Null(handler.Url);
    }

    [Fact]
    public async Task CreatesPaste()
    {
        var handler = new FakeHandler();
        using var client = new PasteMystClient(handler, null);

        await client.CreatePasteAsync(new PasteMystPasteForm
        {
            Title = "Title",
            ExpiresIn = PasteMystExpirations.OneHour,
            IsPrivate = true,
            Tags = ["one", "two"],
            Pasties = [new PasteMystPastyForm { Title = "a.txt", Content = "\"Hello\"\n" }]
        }, TestContext.Current.CancellationToken);

        Assert.Equal("POST", handler.Method?.Method);
        Assert.Equal(BaseUrl + "paste", handler.Url);
        AssertJson(
            """
            {
              "title": "Title",
              "expiresIn": "1h",
              "isPrivate": true,
              "tags": "one,two",
              "pasties": [{ "language": "Autodetect", "title": "a.txt", "code": "\"Hello\"\n" }]
            }
            """,
            handler.Content
        );
    }

    [Fact]
    public async Task EditsPaste()
    {
        var handler = new FakeHandler();
        using var client = new PasteMystClient(handler, "token");
        var form = new PasteMystEditForm(Fixtures.Paste()) { Title = "Edited" };
        form.Tags.Add("new");
        form.Pasties[0].Content = "Changed";

        await client.EditPasteAsync(form, TestContext.Current.CancellationToken);

        Assert.Equal("PATCH", handler.Method?.Method);
        Assert.Equal(BaseUrl + "paste/abc", handler.Url);
        AssertJson(
            """
            {
              "title": "Edited",
              "isPrivate": false,
              "isPublic": true,
              "tags": "one,two,new",
              "pasties": [{ "_id": "p1", "language": "Plain Text", "title": "a.txt", "code": "Changed" }]
            }
            """,
            handler.Content
        );
    }

    [Fact]
    public async Task ClearsTagsOnEdit()
    {
        var handler = new FakeHandler();
        using var client = new PasteMystClient(handler, "token");
        var form = new PasteMystEditForm(Fixtures.Paste());
        form.Tags.Clear();

        await client.EditPasteAsync(form, TestContext.Current.CancellationToken);

        Assert.Equal("", JsonNode.Parse(handler.Content!)!["tags"]?.GetValue<string>());
    }

    [Fact]
    public void EditFormLeavesPasteUnchanged()
    {
        var paste = Fixtures.Paste();
        var form = new PasteMystEditForm(paste);

        form.Tags.Add("new");

        Assert.Equal(["one", "two"], paste.Tags);
    }

    [Fact]
    public void EditFormAcceptsPasteWithoutTags()
    {
        var paste = JsonSerializer.Deserialize<PasteMystPaste>("""{ "_id": "abc", "pasties": [] }""")!;

        Assert.Empty(new PasteMystEditForm(paste).Tags);
    }

    private static void AssertJson(string expected, string? actual)
    {
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual!)), actual);
    }
}
