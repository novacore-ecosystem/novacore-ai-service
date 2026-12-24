using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using NovaCore.AI.IntegrationTests.Support;

namespace NovaCore.AI.IntegrationTests;

public sealed class PackageApiTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    private HttpClient Client(params string[] permissions)
        => TestApi.Client(factory.CreateClient(), permissions);

    [Fact]
    public async Task PublishedVersion_IsASnapshot_ThatLaterEditsCannotChange()
    {
        var client = Client();
        var tag = Unique();
        var file = await TestApi.Upload(client, null, $"guide-{tag}.md", "Version one");
        var draft = await CreateDraft(client, tag, [file]);

        var first = await Publish(client, draft, "1.0.0");
        await TestApi.Upload(client, null, $"guide-{tag}.md", "Version two", file);
        var repeat = await Publish(client, draft, "1.0.0");
        var next = await Publish(client, draft, "1.1.0");

        first.StatusCode.ShouldBe(HttpStatusCode.OK);
        repeat.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        next.StatusCode.ShouldBe(HttpStatusCode.OK);
        var oldHash = (await TestApi.Data(first)).GetProperty("files")[0].GetProperty("sha256").GetString();
        var newHash = (await TestApi.Data(next)).GetProperty("files")[0].GetProperty("sha256").GetString();
        oldHash.ShouldNotBe(newHash);

        var packageId = await PackageIdOf(client, draft);
        var stored = await TestApi.Data(await client.GetAsync($"/admin/marketplace/packages/{packageId}/versions/1.0.0"));
        stored.GetProperty("files")[0].GetProperty("sha256").GetString().ShouldBe(oldHash);
    }

    [Fact]
    public async Task RepublishingUnchangedContent_IsIdempotent()
    {
        var client = Client();
        var tag = Unique();
        var file = await TestApi.Upload(client, null, $"a-{tag}.md", "Same");
        var draft = await CreateDraft(client, tag, [file]);

        var first = await Publish(client, draft, "2.0.0");
        var second = await Publish(client, draft, "2.0.0");

        second.StatusCode.ShouldBe(HttpStatusCode.OK);
        var packageId = await PackageIdOf(client, draft);
        var detail = await TestApi.Data(await client.GetAsync($"/admin/marketplace/packages/{packageId}"));
        detail.GetProperty("versions").GetArrayLength().ShouldBe(1);
        first.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Versions_MustIncrease_AndBeWellFormed()
    {
        var client = Client();
        var tag = Unique();
        var file = await TestApi.Upload(client, null, $"v-{tag}.md", "x");
        var draft = await CreateDraft(client, tag, [file]);
        await Publish(client, draft, "1.2.0");

        var lower = await Publish(client, draft, "1.1.9");
        var malformed = await Publish(client, draft, "one");

        lower.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        malformed.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Manifest_KeepsFolderPaths_AndHidesStorageKeys()
    {
        var client = Client();
        var tag = Unique();
        var folder = await TestApi.Folder(client, $"docs-{tag}");
        var file = await TestApi.Upload(client, folder, "intro.md", "Hello");
        var draft = await CreateDraft(client, tag, [file]);

        var response = await Publish(client, draft, "1.0.0");
        var text = await response.Content.ReadAsStringAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        text.ShouldContain($"docs-{tag}/intro.md");
        text.ShouldNotContain("assetKey", Case.Insensitive);
        text.ShouldNotContain("marketplace/");
    }

    [Fact]
    public async Task Draft_RejectsFilesThatDoNotExist()
    {
        var client = Client();

        var response = await client.PostAsJsonAsync(
            "/admin/packages/drafts",
            new
            {
                name = "Broken",
                publisherName = "Acme",
                fileIds = new[] { Guid.NewGuid() },
            });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Discovery_FiltersByKeywordCategoryTagAndPublisher_AndHidesWithdrawn()
    {
        var client = Client();
        var tag = Unique();
        var file = await TestApi.Upload(client, null, $"d-{tag}.md", "content");
        var draft = await CreateDraft(
            client,
            tag,
            [file],
            category: "support",
            tags: [$"tag-{tag}"],
            publisher: $"Publisher {tag}");
        await Publish(client, draft, "1.0.0");
        var packageId = await PackageIdOf(client, draft);

        var byText = await Search(client, $"text=Package {tag}");
        var byCategory = await Search(client, $"category=support&text={tag}");
        var byTag = await Search(client, $"tags=tag-{tag}");
        var byPublisher = await Search(client, $"publisher=Publisher {tag}");
        var noMatch = await Search(client, $"text={tag}&category=other");
        await client.PostAsync($"/admin/packages/{packageId}/withdraw", null);
        var afterWithdraw = await Search(client, $"text={tag}");
        var mine = await Data(await client.GetAsync($"/admin/packages/mine?text={tag}"));

        byText.ShouldBe(1);
        byCategory.ShouldBe(1);
        byTag.ShouldBe(1);
        byPublisher.ShouldBe(1);
        noMatch.ShouldBe(0);
        afterWithdraw.ShouldBe(0);
        mine.GetProperty("totalCount").GetInt32().ShouldBe(1);
    }

    [Fact]
    public async Task Marketplace_RequiresItsPermission()
    {
        var client = Client("ai-service:packages:view");

        var response = await client.GetAsync("/admin/marketplace/packages");

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static string Unique()
        => Guid.NewGuid().ToString("N")[..8];

    private static Task<JsonElement> Data(HttpResponseMessage response)
        => TestApi.Data(response);

    private static async Task<int> Search(
        HttpClient client,
        string query)
    {
        var data = await TestApi.Data(await client.GetAsync($"/admin/marketplace/packages?{query}"));

        return data.GetProperty("totalCount").GetInt32();
    }

    private static async Task<Guid> CreateDraft(
        HttpClient client,
        string tag,
        Guid[] files,
        string category = "general",
        string[]? tags = null,
        string? publisher = null)
    {
        var data = await TestApi.Data(await client.PostAsJsonAsync(
            "/admin/packages/drafts",
            new
            {
                name = $"Package {tag}",
                description = "Test package",
                category,
                tags = tags ?? [],
                publisherName = publisher ?? "Acme",
                fileIds = files,
            }));

        return data.GetProperty("id").GetGuid();
    }

    private static Task<HttpResponseMessage> Publish(
        HttpClient client,
        Guid draft,
        string version)
        => client.PostAsJsonAsync(
            $"/admin/packages/drafts/{draft}/publish",
            new { version, notes = "notes" });

    private static async Task<Guid> PackageIdOf(
        HttpClient client,
        Guid draft)
    {
        var data = await TestApi.Data(await client.GetAsync($"/admin/packages/drafts/{draft}"));

        return data.GetProperty("packageId").GetGuid();
    }
}
