using MediatR;
using NovaCore.AI.Application.Features.Context.Commands.PurgeDeletedFiles;
using NovaCore.AI.Application.Features.Context.Commands.PurgeExpiredUploads;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Application.Common.Context;

namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Same API with very short lifetimes, to observe expiry and cleanup
/// </summary>
public sealed class ShortLifetimeFactory : AiApiFactory
{
    protected override void ConfigureSettings(IWebHostBuilder builder)
    {
        builder.UseSetting("Storage:Context:UrlLifetime", "00:00:02");
        builder.UseSetting("Storage:Context:PendingTtl", "00:00:01");
        builder.UseSetting("Storage:Context:DeletedRetention", "00:00:00");
    }
}

public sealed class ContextLifecycleTests(ShortLifetimeFactory factory) : IClassFixture<ShortLifetimeFactory>
{
    private HttpClient Client()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestTokens.Create("ai-service:contexts:view", "ai-service:contexts:create", "ai-service:contexts:update", "ai-service:contexts:delete"));

        return client;
    }

    [Fact]
    public async Task SignedUploadUrl_StopsWorkingAfterItsLifetime()
    {
        var client = Client();
        var ticket = await RequestUpload(client, "late.txt", 4);
        await Task.Delay(TimeSpan.FromSeconds(3.5));

        var response = await PutAsync(ticket.Url, "late");

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task AbandonedUpload_IsGivenUpAndItsObjectRemoved()
    {
        var client = Client();
        var ticket = await RequestUpload(client, "abandoned.txt", 4);
        (await PutAsync(ticket.Url, "data")).IsSuccessStatusCode.ShouldBeTrue();
        await Task.Delay(TimeSpan.FromSeconds(1.5));

        var purged = await Purge(s => s.Send(new PurgeExpiredUploadsCommand()));
        var confirm = await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);

        purged.ShouldBeGreaterThanOrEqualTo(1);
        confirm.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await HeadAsync(ticket.FileId)).ShouldBeNull();
    }

    [Fact]
    public async Task DeletedFile_IsPurgedMetadataFirstThenObject()
    {
        var client = Client();
        var ticket = await RequestUpload(client, "bye.txt", 3);
        await PutAsync(ticket.Url, "bye");
        await client.PostAsync($"/admin/context/files/{ticket.FileId}/versions/{ticket.VersionNo}/confirm", null);
        (await HeadAsync(ticket.FileId)).ShouldNotBeNull();

        await client.DeleteAsync($"/admin/context/files/{ticket.FileId}");
        await Task.Delay(100);
        var purged = await Purge(s => s.Send(new PurgeDeletedFilesCommand()));

        purged.ShouldBeGreaterThanOrEqualTo(1);
        (await HeadAsync(ticket.FileId)).ShouldBeNull();
        await using var scope = factory.Services.CreateAsyncScope();
        var file = await scope.ServiceProvider.GetRequiredService<IContextStore>().FindFileAsync(ticket.FileId);
        file.ShouldBeNull();
    }

    private sealed record Ticket(Guid FileId, int VersionNo, string Url);

    private static async Task<Ticket> RequestUpload(HttpClient client, string name, long size)
    {
        var response = await client.PostAsJsonAsync(
            "/admin/context/files/upload-url",
            new { name, contentType = "text/plain", size });
        var text = await response.Content.ReadAsStringAsync();
        response.IsSuccessStatusCode.ShouldBeTrue(text);
        var data = JsonDocument.Parse(text).RootElement.GetProperty("data");

        return new Ticket(
            data.GetProperty("fileId").GetGuid(),
            data.GetProperty("versionNo").GetInt32(),
            data.GetProperty("url").GetString()!);
    }

    private static async Task<HttpResponseMessage> PutAsync(string url, string content)
    {
        using var http = new HttpClient();
        var message = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = new StringContent(content, Encoding.UTF8, "text/plain"),
        };
        message.Content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");

        return await http.SendAsync(message);
    }

    private async Task<int> Purge(Func<ISender, Task<int>> run)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        return await run(scope.ServiceProvider.GetRequiredService<ISender>());
    }

    private async Task<StoredObjectInfo?> HeadAsync(Guid fileId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IContextStore>();
        var versions = await store.ListVersionsOfFilesAsync([fileId]);
        var key = versions.Length == 0
            ? ContextStorageKeys.ForVersion("host", fileId, 1)
            : versions[0].StorageKey;

        return await scope.ServiceProvider.GetRequiredService<IObjectStorage>().HeadAsync(key);
    }
}
