using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.IntegrationTests.Support;

namespace NovaCore.AI.IntegrationTests;

public sealed class MarketplaceAccessTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    private readonly WebApplicationFactory<Program> _tenants = factory.WithWebHostBuilder(builder =>
        builder.ConfigureTestServices(services =>
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ITenantContext, HeaderTenantContext>();
        }));

    private HttpClient As(Guid tenant)
    {
        var client = TestApi.Client(_tenants.CreateClient());
        client.DefaultRequestHeaders.Add(HeaderTenantContext.Header, tenant.ToString());

        return client;
    }

    [Fact]
    public async Task OnlyThePublisher_CanDecide_AndOnlyTheRequester_CanCancel()
    {
        var (publisher, requester, stranger) = Tenants();
        var package = await PublishPackage(As(publisher), "decide");
        var request = await RequestAccess(As(requester), package.PackageId);

        var byRequester = await As(requester).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { });
        var byStranger = await As(stranger).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { });
        var cancelByPublisher = await As(publisher).PostAsync($"/admin/marketplace/access-requests/{request}/cancel", null);
        var approved = await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { note = "ok" });
        var again = await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/reject", new { });

        byRequester.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        byStranger.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        cancelByPublisher.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        approved.StatusCode.ShouldBe(HttpStatusCode.OK);
        again.IsSuccessStatusCode.ShouldBeFalse();
    }

    [Fact]
    public async Task Requests_AreVisibleOnlyToTheirTwoTenants_AndRepeatsReturnTheSameOne()
    {
        var (publisher, requester, stranger) = Tenants();
        var package = await PublishPackage(As(publisher), "visible");

        var first = await RequestAccess(As(requester), package.PackageId);
        var second = await RequestAccess(As(requester), package.PackageId);
        var incoming = await List(As(publisher), true);
        var outgoing = await List(As(requester), false);
        var strangerIncoming = await List(As(stranger), true);

        second.ShouldBe(first);
        incoming.ShouldContain(first);
        outgoing.ShouldContain(first);
        strangerIncoming.ShouldNotContain(first);
    }

    [Fact]
    public async Task Publisher_CannotRequestOwnPackage_AndWithdrawnPackagesCannotBeRequested()
    {
        var (publisher, requester, _) = Tenants();
        var package = await PublishPackage(As(publisher), "own");

        var own = await As(publisher).PostAsJsonAsync(
            $"/admin/marketplace/packages/{package.PackageId}/access-requests",
            new { requesterName = "Me" });
        await As(publisher).PostAsync($"/admin/packages/{package.PackageId}/withdraw", null);
        var afterWithdraw = await As(requester).PostAsJsonAsync(
            $"/admin/marketplace/packages/{package.PackageId}/access-requests",
            new { requesterName = "Them" });

        own.IsSuccessStatusCode.ShouldBeFalse();
        afterWithdraw.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RejectedRequester_CanAskAgain()
    {
        var (publisher, requester, _) = Tenants();
        var package = await PublishPackage(As(publisher), "again");
        var first = await RequestAccess(As(requester), package.PackageId);
        await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{first}/reject", new { note = "no" });

        var second = await RequestAccess(As(requester), package.PackageId);

        second.ShouldNotBe(first);
    }

    [Fact]
    public async Task Import_NeedsApproval()
    {
        var (publisher, requester, _) = Tenants();
        var package = await PublishPackage(As(publisher), "gate");
        var url = $"/admin/packages/{package.PackageId}/versions/1.0.0/import";

        var none = await As(requester).PostAsync(url, null);
        var request = await RequestAccess(As(requester), package.PackageId);
        var pending = await As(requester).PostAsync(url, null);
        await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/reject", new { });
        var rejected = await As(requester).PostAsync(url, null);

        none.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        pending.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        rejected.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Import_ClonesIntoTheRequesterNamespace_AndStaysIndependent()
    {
        var (publisher, requester, _) = Tenants();
        var source = As(publisher);
        var package = await PublishPackage(source, "clone");
        var request = await RequestAccess(As(requester), package.PackageId);
        await source.PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { });
        var buyer = As(requester);

        var imported = await TestApi.Data(await buyer.PostAsync(
            $"/admin/packages/{package.PackageId}/versions/1.0.0/import",
            null));
        var again = await TestApi.Data(await buyer.PostAsync(
            $"/admin/packages/{package.PackageId}/versions/1.0.0/import",
            null));
        var folderId = imported.GetProperty("folderId").GetGuid();
        var files = await TestApi.Data(await buyer.GetAsync($"/admin/context/files?folderId={folderId}"));
        var clone = files.GetProperty("items")[0];
        var cloneId = clone.GetProperty("id").GetGuid();
        var download = await TestApi.Data(await buyer.GetAsync($"/admin/context/files/{cloneId}/download-url"));
        var url = download.GetProperty("url").GetString()!;

        // Idempotent and marked
        again.GetProperty("id").GetGuid().ShouldBe(imported.GetProperty("id").GetGuid());
        files.GetProperty("totalCount").GetInt32().ShouldBe(1);
        clone.GetProperty("sourcePackage").GetString()!.ShouldContain(package.PackageId.ToString("N"));
        clone.GetProperty("currentVersion").GetInt32().ShouldBe(1);

        // Own namespace
        url.ShouldContain($"tenants/{requester:N}/context/");
        url.ShouldNotContain("marketplace/");
        url.ShouldNotContain(publisher.ToString("N"));
        clone.GetProperty("id").GetGuid().ShouldNotBe(package.FileId);

        // Independence in both directions
        await TestApi.Upload(buyer, folderId, "doc.md", "Edited by buyer", cloneId);
        await source.DeleteAsync($"/admin/context/files/{package.FileId}");
        using var http = new HttpClient();
        var latest = await TestApi.Data(await buyer.GetAsync($"/admin/context/files/{cloneId}/download-url"));
        var body = await http.GetStringAsync(latest.GetProperty("url").GetString()!);
        var original = await TestApi.Data(await buyer.GetAsync($"/admin/context/files/{cloneId}/download-url?version=1"));
        var originalBody = await http.GetStringAsync(original.GetProperty("url").GetString()!);
        var published = await TestApi.Data(await source.GetAsync($"/admin/marketplace/packages/{package.PackageId}/versions/1.0.0"));

        body.ShouldBe("Edited by buyer");
        originalBody.ShouldBe("Original text");
        published.GetProperty("files").GetArrayLength().ShouldBe(1);
    }

    [Fact]
    public async Task Import_DoesNotActivateAnything()
    {
        var (publisher, requester, _) = Tenants();
        var package = await PublishPackage(As(publisher), "inert");
        var request = await RequestAccess(As(requester), package.PackageId);
        await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { });
        var buyer = As(requester);
        var before = await TestApi.Data(await buyer.GetAsync("/admin/context/assignments"));

        await buyer.PostAsync($"/admin/packages/{package.PackageId}/versions/1.0.0/import", null);
        var after = await TestApi.Data(await buyer.GetAsync("/admin/context/assignments"));

        after.GetArrayLength().ShouldBe(before.GetArrayLength());
    }

    [Fact]
    public async Task Import_OfAnUnknownVersion_IsNotFound()
    {
        var (publisher, requester, _) = Tenants();
        var package = await PublishPackage(As(publisher), "missing");
        var request = await RequestAccess(As(requester), package.PackageId);
        await As(publisher).PostAsJsonAsync($"/admin/marketplace/access-requests/{request}/approve", new { });

        var response = await As(requester).PostAsync($"/admin/packages/{package.PackageId}/versions/9.9.9/import", null);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static (Guid Publisher, Guid Requester, Guid Stranger) Tenants()
        => (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

    private sealed record Published(Guid PackageId, Guid FileId);

    private static async Task<Published> PublishPackage(
        HttpClient client,
        string label)
    {
        var tag = $"{label}-{Guid.NewGuid():N}"[..20];
        var folder = await TestApi.Folder(client, $"src-{tag}");
        var file = await TestApi.Upload(client, folder, "doc.md", "Original text");
        var draft = await TestApi.Data(await client.PostAsJsonAsync(
            "/admin/packages/drafts",
            new
            {
                name = $"Pack {tag}",
                publisherName = "Publisher",
                fileIds = new[] { file },
            }));
        var draftId = draft.GetProperty("id").GetGuid();
        var response = await client.PostAsJsonAsync(
            $"/admin/packages/drafts/{draftId}/publish",
            new { version = "1.0.0" });
        await TestApi.Data(response);
        var after = await TestApi.Data(await client.GetAsync($"/admin/packages/drafts/{draftId}"));

        return new Published(after.GetProperty("packageId").GetGuid(), file);
    }

    private static async Task<Guid> RequestAccess(
        HttpClient client,
        Guid packageId)
    {
        var data = await TestApi.Data(await client.PostAsJsonAsync(
            $"/admin/marketplace/packages/{packageId}/access-requests",
            new { requesterName = "Requester", message = "Please" }));

        return data.GetProperty("id").GetGuid();
    }

    private static async Task<List<Guid>> List(
        HttpClient client,
        bool incoming)
    {
        var data = await TestApi.Data(await client.GetAsync(
            $"/admin/marketplace/access-requests?incoming={incoming.ToString().ToLowerInvariant()}&pageSize=100"));

        return [.. data.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetGuid())];
    }
}
