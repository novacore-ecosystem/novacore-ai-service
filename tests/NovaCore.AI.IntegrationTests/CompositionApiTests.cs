using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace NovaCore.AI.IntegrationTests;

public sealed class CompositionApiTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    private static readonly string[] _perms =
    [
        "ai-service:contexts:view",
        "ai-service:contexts:create", "ai-service:contexts:update", "ai-service:contexts:delete",
        "ai-service:executions:execute",
        "ai-service:configs:view",
        "ai-service:configs:update", "ai-service:configs:delete",
    ];

    private HttpClient Client(params string[] permissions)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestTokens.Create(permissions.Length == 0 ? _perms : permissions));

        return client;
    }

    [Fact]
    public async Task Assigned_ContextIsComposedInRuleOrder_AndCachedUntilAFileChanges()
    {
        var client = Client();
        var app = "app-" + Guid.NewGuid().ToString("N")[..6];
        var folder = await Folder(client, "Brand-" + app);
        var tagged = await Upload(client, null, "tone.md", "Warm and brief.");
        await client.PutAsJsonAsync($"/admin/context/files/{tagged}/classification", new { category = "voice", tags = new[] { "writer" } });
        var guide = await Upload(client, folder, "guide.md", "Use the brand name.");

        var configuration = await Data(await client.PostAsJsonAsync(
            "/admin/context/configurations",
            new
            {
                name = "cfg-" + app,
                selectors = new object[]
                {
                    new { kind = "Folder", targetId = folder, includeSubfolders = true },
                    new { kind = "Tag", key = "writer" },
                },
            }));
        var configurationId = configuration.GetProperty("id").GetGuid();

        var beforeAssign = await Compose(client, app);
        await client.PutAsJsonAsync(
            "/admin/context/assignments",
            new { application = app, feature = "*", configurationId });
        var first = await Compose(client, app);
        var second = await Compose(client, app);

        beforeAssign.ValueKind.ShouldBe(JsonValueKind.Null);
        var text = first.GetProperty("text").GetString()!;
        text.IndexOf("Use the brand name.", StringComparison.Ordinal)
            .ShouldBeLessThan(text.IndexOf("Warm and brief.", StringComparison.Ordinal));
        first.GetProperty("fromCache").GetBoolean().ShouldBeFalse();
        second.GetProperty("fromCache").GetBoolean().ShouldBeTrue();

        var ticket = await RequestUpload(client, guide, "Use the NEW brand name.");
        await Put(ticket.Url, "Use the NEW brand name.");
        await client.PostAsync($"/admin/context/files/{guide}/versions/{ticket.VersionNo}/confirm", null);
        var third = await Compose(client, app);

        third.GetProperty("fromCache").GetBoolean().ShouldBeFalse();
        third.GetProperty("text").GetString()!.ShouldContain("NEW brand name");
    }

    [Fact]
    public async Task ChangingTheConfiguration_ChangesTheResultImmediately()
    {
        var client = Client();
        var app = "cfg-" + Guid.NewGuid().ToString("N")[..6];
        var a = await Upload(client, null, "a-" + app + ".md", "Alpha");
        var b = await Upload(client, null, "b-" + app + ".md", "Beta");
        var configuration = await Data(await client.PostAsJsonAsync(
            "/admin/context/configurations",
            new { name = app, selectors = new object[] { new { kind = "File", targetId = a } } }));
        var id = configuration.GetProperty("id").GetGuid();
        await client.PutAsJsonAsync("/admin/context/assignments", new { application = app, feature = "chat", configurationId = id });
        var before = await Compose(client, app, "chat");

        await client.PutAsJsonAsync(
            $"/admin/context/configurations/{id}",
            new { name = app, selectors = new object[] { new { kind = "File", targetId = b } } });
        var after = await Compose(client, app, "chat");

        before.GetProperty("text").GetString()!.ShouldContain("Alpha");
        after.GetProperty("text").GetString()!.ShouldContain("Beta");
        after.GetProperty("text").GetString()!.ShouldNotContain("Alpha");
    }

    [Fact]
    public async Task AssignedConfiguration_CannotBeDeleted()
    {
        var client = Client();
        var app = "del-" + Guid.NewGuid().ToString("N")[..6];
        var a = await Upload(client, null, app + ".md", "x");
        var configuration = await Data(await client.PostAsJsonAsync(
            "/admin/context/configurations",
            new { name = app, selectors = new object[] { new { kind = "File", targetId = a } } }));
        var id = configuration.GetProperty("id").GetGuid();
        await client.PutAsJsonAsync("/admin/context/assignments", new { application = app, feature = "*", configurationId = id });

        var response = await client.DeleteAsync($"/admin/context/configurations/{id}");

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Configuration_RejectsMissingTargets()
    {
        var response = await Client().PostAsJsonAsync(
            "/admin/context/configurations",
            new { name = "bad-" + Guid.NewGuid().ToString("N")[..6], selectors = new object[] { new { kind = "Folder", targetId = Guid.NewGuid() } } });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Chat_WithContext_ReportsHowMuchContextWasUsed()
    {
        var client = Client();
        var app = "chat-" + Guid.NewGuid().ToString("N")[..6];
        var file = await Upload(client, null, app + ".md", "Refunds take 5 days.");
        var configuration = await Data(await client.PostAsJsonAsync(
            "/admin/context/configurations",
            new { name = app, selectors = new object[] { new { kind = "File", targetId = file } } }));
        await client.PutAsJsonAsync(
            "/admin/context/assignments",
            new { application = app, feature = "chat", configurationId = configuration.GetProperty("id").GetGuid() });

        var response = await client.PostAsJsonAsync(
            "/internal/ai/chat",
            new
            {
                application = app,
                feature = "chat",
                useContext = true,
                messages = new[] { new { role = "user", content = "refund?" } },
            });
        var data = await Data(response);

        data.GetProperty("context").GetProperty("files").GetInt32().ShouldBe(1);
        data.GetProperty("context").GetProperty("tokens").GetInt32().ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task Compose_RequiresContextPermission()
    {
        var response = await Client("ai-service:executions:execute").PostAsJsonAsync(
            "/internal/ai/context/compose",
            new { application = "x", feature = "y" });

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private sealed record Ticket(int VersionNo, string Url);

    private static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        response.IsSuccessStatusCode.ShouldBeTrue(text);

        return JsonDocument.Parse(text).RootElement.GetProperty("data").Clone();
    }

    private static Task<JsonElement> Compose(HttpClient client, string app, string feature = "anything")
        => client
            .PostAsJsonAsync("/internal/ai/context/compose", new { application = app, feature })
            .ContinueWith(t => Data(t.Result)).Unwrap();

    private static async Task<Guid> Folder(HttpClient client, string name)
    {
        var data = await Data(await client.PostAsJsonAsync("/admin/context/folders", new { parentId = (Guid?)null, name }));

        return data.GetProperty("id").GetGuid();
    }

    private static async Task<Ticket> RequestUpload(HttpClient client, Guid? fileId, string content, Guid? folderId = null, string name = "x.md")
    {
        var data = await Data(await client.PostAsJsonAsync(
            "/admin/context/files/upload-url",
            new { folderId, fileId, name, contentType = "text/markdown", size = Encoding.UTF8.GetByteCount(content) }));

        return new Ticket(data.GetProperty("versionNo").GetInt32(), data.GetProperty("url").GetString()!);
    }

    private static async Task Put(string url, string content)
    {
        using var http = new HttpClient();
        var message = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = new StringContent(content, Encoding.UTF8),
        };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("text/markdown");
        var response = await http.SendAsync(message);
        response.IsSuccessStatusCode.ShouldBeTrue(await response.Content.ReadAsStringAsync());
    }

    private static async Task<Guid> Upload(HttpClient client, Guid? folderId, string name, string content)
    {
        var data = await Data(await client.PostAsJsonAsync(
            "/admin/context/files/upload-url",
            new { folderId, name, contentType = "text/markdown", size = Encoding.UTF8.GetByteCount(content) }));
        var fileId = data.GetProperty("fileId").GetGuid();
        await Put(data.GetProperty("url").GetString()!, content);
        var confirm = await client.PostAsync($"/admin/context/files/{fileId}/versions/{data.GetProperty("versionNo").GetInt32()}/confirm", null);
        confirm.StatusCode.ShouldBe(HttpStatusCode.OK);

        return fileId;
    }
}
