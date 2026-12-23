using System.Text.Json;

namespace PasteMystNet.Tests;

internal static class Fixtures
{
    public const string PasteJson =
        """
        {
          "_id": "abc",
          "ownerId": "owner",
          "title": "Title",
          "createdAt": 1708644974,
          "expiresIn": "1h",
          "deletesAt": 1708648574,
          "stars": 3,
          "isPrivate": false,
          "isPublic": true,
          "encrypted": false,
          "tags": ["one", "two"],
          "pasties": [{ "_id": "p1", "language": "Plain Text", "title": "a.txt", "code": "Hello" }],
          "edits": [
            { "_id": "e1", "editId": 0, "editType": 3, "metadata": ["p1"], "edit": "Old", "editedAt": 1708644975 }
          ]
        }
        """;

    public static PasteMystPaste Paste()
    {
        return JsonSerializer.Deserialize<PasteMystPaste>(PasteJson)!;
    }
}
