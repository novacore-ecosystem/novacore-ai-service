using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace NovaCore.AI.IntegrationTests;

public sealed class ContextApiTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    private static readonly string[] _perms = ["ai-service:contexts:view", "ai-service:contexts:create", "ai-service:contexts:update", "ai-service:contexts:delete"];

    private HttpClient Client(params string[] permissions)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestTokens.Create(permissions.Length == 0 ? _perms : permissions));

        return client;
    }

    [Fact]
    public async Task Folders_CanBeNestedRenamedAndMoved_WithDescendantPathsFollowing()
    {
        var client = Client();
        var a = await CreateFolder(client, null, "A-" + Guid.NewGuid().ToString("N")[..6]);
        var b = await CreateFolder(client, a.Id, "B");
        var c = await CreateFolder(client, b.Id, "C");

        var rename = await client.PutAsJsonAsync($"/admin/context/folders/{a.Id}/name", new { name = "Renamed" });
        var after = await Data(await client.GetAsync($"/admin/context/browse?folderId={c.Id}"));

        rename.StatusCode.ShouldBe(HttpStatusCode.OK);
        after.GetProperty("folder").GetProperty("path").GetString().ShouldBe("/Renamed/B/C");
        after.GetProperty("breadcrumb").GetArrayLength().ShouldBe(3);
    }

    [Fact]
    public async Task Folder_CannotBeMovedIntoItsOwnChild()
    {
        var client = Client();
        var a = await CreateFolder(client, null, "Loop-" + Guid.NewGuid().ToString("N")[..6]);
        var b = await CreateFolder(client, a.Id, "Child");

        var response = await client.PutAsJsonAsync($"/admin/context/folders/{a.Id}/parent", new { targetFolderId = b.Id });

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DuplicateSiblingName_IsAConflictRegardlessOfCase()
    {
        var client = Client();
        var parent = await CreateFolder(client, null, "Dup-" + Guid.NewGuid().ToString("N")[..6]);
        await CreateFolder(client, parent.Id, "Policies");

        var response = await client.PostAsJsonAsync("/admin/context/folders", new { parentId = parent.Id, name = "policies" });

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task PathLikeNames_AreRejected()
    {
        var response = await Client().PostAsJsonAsync("/admin/context/folders", new { parentId = (Guid?)null, name = "../../other" });

        response.StatusCode.ShouldNotBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Upload_GoesThroughSignedUrlsAndComesBackIdentical()
    {
        var client = Client();
        var folder = await CreateFolder(client, null, "Up-" + Guid.NewGuid().ToString("N")[..6]);

        var file = await Upload(client, folder.Id, "guide.md", "# Care guide\nBe kind.");
        var ticket = await Data(await client.GetAsync($"/admin/context/files/{file}/download-url"));
        var downloaded = await new HttpClient().GetStringAsync(ticket.GetProperty("url").GetString());

        downloaded.ShouldBe("# Care guide\nBe kind.");
    }

    [Fact]
    public async Task ConfirmWithoutUpload_IsRejectedAndFileStaysHidden()
    {
        var client = Client();
        var folder = await CreateFolder(client, null, "NoUp-" + Guid.NewGuid().ToString("N")[..6]);
        var ticket = await RequestUpload(client, folder.Id, "ghost.txt", 5, null);

        var confirm = await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);
        var browse = await Data(await client.GetAsync($"/admin/context/browse?folderId={folder.Id}"));

        confirm.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        browse.GetProperty("files").GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task ConfirmTwice_IsIdempotent()
    {
        var client = Client();
        var folder = await CreateFolder(client, null, "Idem-" + Guid.NewGuid().ToString("N")[..6]);
        var ticket = await RequestUpload(client, folder.Id, "a.txt", 3, null);
        await Put(ticket, "abc");

        var first = await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);
        var second = await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        second.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RepeatedUploadRequest_WithSameKey_ReturnsTheSameUpload()
    {
        var client = Client();
        var folder = await CreateFolder(client, null, "Key-" + Guid.NewGuid().ToString("N")[..6]);
        var key = Guid.NewGuid().ToString();

        var first = await RequestUpload(client, folder.Id, "k.txt", 3, key);
        var second = await RequestUpload(client, folder.Id, "k.txt", 3, key);

        second.FileId.ShouldBe(first.FileId);
        second.VersionNo.ShouldBe(first.VersionNo);
    }

    [Fact]
    public async Task NewVersion_KeepsOldContentDownloadable()
    {
        var client = Client();
        var folder = await CreateFolder(client, null, "Ver-" + Guid.NewGuid().ToString("N")[..6]);
        var fileId = await Upload(client, folder.Id, "v.txt", "one");
        var ticket = await RequestUpload(client, null, "v.txt", 3, null, fileId);
        await Put(ticket, "two");
        await client.PostAsync($"/admin/context/files/{fileId}/versions/{ticket.VersionNo}/confirm", null);

        var v1 = await Data(await client.GetAsync($"/admin/context/files/{fileId}/download-url?version=1"));
        var v2 = await Data(await client.GetAsync($"/admin/context/files/{fileId}/download-url"));
        var versions = await Data(await client.GetAsync($"/admin/context/files/{fileId}/versions"));

        (await new HttpClient().GetStringAsync(v1.GetProperty("url").GetString())).ShouldBe("one");
        (await new HttpClient().GetStringAsync(v2.GetProperty("url").GetString())).ShouldBe("two");
        versions.GetArrayLength().ShouldBe(2);
    }

    [Fact]
    public async Task Upload_RejectsDisallowedTypeAndOversize()
    {
        var client = Client();

        var type = await client.PostAsJsonAsync("/admin/context/files/upload-url", new { name = "x.exe", contentType = "application/x-msdownload", size = 10 });
        var size = await client.PostAsJsonAsync("/admin/context/files/upload-url", new { name = "x.txt", contentType = "text/plain", size = 999_999_999 });

        type.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        size.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Search_FiltersByTextTagCategoryAndFolderBranch()
    {
        var client = Client();
        var root = await CreateFolder(client, null, "Srch-" + Guid.NewGuid().ToString("N")[..6]);
        var sub = await CreateFolder(client, root.Id, "Sub");
        var f1 = await Upload(client, root.Id, "refund-policy.txt", "r");
        var f2 = await Upload(client, sub.Id, "brand-voice.txt", "b");
        await client.PutAsJsonAsync($"/admin/context/files/{f1}/classification", new { category = "policy", tags = new[] { "Care", "refund" } });
        await client.PutAsJsonAsync($"/admin/context/files/{f2}/classification", new { category = "brand", tags = new[] { "care" } });

        var all = await Search(client, $"folderId={root.Id}");
        var byTag = await Search(client, $"folderId={root.Id}&tags=care&tags=refund");
        var byCategory = await Search(client, $"folderId={root.Id}&category=brand");
        var byText = await Search(client, $"folderId={root.Id}&text=REFUND");
        var topOnly = await Search(client, $"folderId={root.Id}&includeSubfolders=false");

        all.ShouldBe([f1, f2], ignoreOrder: true);
        byTag.ShouldBe([f1]);
        byCategory.ShouldBe([f2]);
        byText.ShouldBe([f1]);
        topOnly.ShouldBe([f1]);
    }

    [Fact]
    public async Task DeleteFolder_HidesItsWholeBranch()
    {
        var client = Client();
        var root = await CreateFolder(client, null, "Del-" + Guid.NewGuid().ToString("N")[..6]);
        var sub = await CreateFolder(client, root.Id, "Sub");
        var file = await Upload(client, sub.Id, "x.txt", "x");

        var delete = await client.DeleteAsync($"/admin/context/folders/{root.Id}");
        var get = await client.GetAsync($"/admin/context/files/{file}");
        var browse = await client.GetAsync($"/admin/context/browse?folderId={sub.Id}");

        delete.StatusCode.ShouldBe(HttpStatusCode.OK);
        get.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        browse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Bulk_ReportsEachItemSeparately()
    {
        var client = Client();
        var target = await CreateFolder(client, null, "BT-" + Guid.NewGuid().ToString("N")[..6]);
        var source = await CreateFolder(client, null, "BS-" + Guid.NewGuid().ToString("N")[..6]);
        var good = await Upload(client, source.Id, "a.txt", "a");
        var missing = Guid.NewGuid();

        var response = await client.PostAsJsonAsync(
            "/admin/context/bulk/move",
            new
            {
                items = new[] { new { id = good, isFolder = false }, new { id = missing, isFolder = false } },
                targetFolderId = target.Id,
            });
        var results = await Data(response);

        results[0].GetProperty("success").GetBoolean().ShouldBeTrue();
        results[1].GetProperty("success").GetBoolean().ShouldBeFalse();
        var moved = await Data(await client.GetAsync($"/admin/context/files/{good}"));
        moved.GetProperty("folderId").GetGuid().ShouldBe(target.Id);
    }

    [Fact]
    public async Task ViewOnlyPermission_CannotChange()
    {
        var client = Client("ai-service:contexts:view");

        var response = await client.PostAsJsonAsync("/admin/context/folders", new { parentId = (Guid?)null, name = "nope" });

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private sealed record FolderRef(Guid Id);

    private sealed record Ticket(Guid FileId, int VersionNo, string Url, Dictionary<string, string> Headers);

    private static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        response.IsSuccessStatusCode.ShouldBeTrue(text);

        return JsonDocument.Parse(text).RootElement.GetProperty("data").Clone();
    }

    private static async Task<FolderRef> CreateFolder(HttpClient client, Guid? parentId, string name)
    {
        var response = await client.PostAsJsonAsync("/admin/context/folders", new { parentId, name });
        var data = await Data(response);

        return new FolderRef(data.GetProperty("id").GetGuid());
    }

    private static async Task<Ticket> RequestUpload(
        HttpClient client,
        Guid? folderId,
        string name,
        long size,
        string? key,
        Guid? fileId = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/admin/context/files/upload-url")
        {
            Content = JsonContent.Create(new { folderId, fileId, name, contentType = "text/plain", size }),
        };
        if (key is not null) request.Headers.Add("Idempotency-Key", key);

        var data = await Data(await client.SendAsync(request));

        return new Ticket(
            data.GetProperty("fileId").GetGuid(),
            data.GetProperty("versionNo").GetInt32(),
            data.GetProperty("url").GetString()!,
            data.GetProperty("headers").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()!));
    }

    private static async Task Put(Ticket ticket, string content)
    {
        using var http = new HttpClient();
        var message = new HttpRequestMessage(HttpMethod.Put, ticket.Url)
        {
            Content = new StringContent(content, Encoding.UTF8, "text/plain"),
        };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        var response = await http.SendAsync(message);
        response.IsSuccessStatusCode.ShouldBeTrue(await response.Content.ReadAsStringAsync());
    }

    private static async Task<Guid> Upload(HttpClient client, Guid? folderId, string name, string content)
    {
        var ticket = await RequestUpload(client, folderId, name, Encoding.UTF8.GetByteCount(content), null);
        await Put(ticket, content);
        var confirm = await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);
        confirm.StatusCode.ShouldBe(HttpStatusCode.OK, await confirm.Content.ReadAsStringAsync());

        return ticket.FileId;
    }

    private static async Task<Guid[]> Search(HttpClient client, string query)
    {
        var data = await Data(await client.GetAsync($"/admin/context/files?{query}"));

        return [.. data.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetGuid())];
    }
}
