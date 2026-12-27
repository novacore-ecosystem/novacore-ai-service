using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace NovaCore.AI.IntegrationTests.Support;

/// <summary>
/// Shared helpers for tests that drive the HTTP API
/// </summary>
public static class TestApi
{
    public static readonly string[] AllPermissions =
    [
        "ai-service:contexts:view",
        "ai-service:contexts:create", "ai-service:contexts:update", "ai-service:contexts:delete",
        "ai-service:packages:view",
        "ai-service:packages:create", "ai-service:packages:update", "ai-service:packages:delete", "ai-service:packages:publish", "ai-service:packages:import",
        "ai-service:marketplaces:browse",
        "ai-service:marketplaces:share",
    ];

    public static HttpClient Client(
        HttpClient client,
        params string[] permissions)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestTokens.Create(permissions.Length == 0 ? AllPermissions : permissions));

        return client;
    }

    public static async Task<JsonElement> Data(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        response.IsSuccessStatusCode.ShouldBeTrue(text);

        return JsonDocument.Parse(text).RootElement.GetProperty("data").Clone();
    }

    public static async Task<Guid> Upload(
        HttpClient client,
        Guid? folderId,
        string name,
        string content,
        Guid? fileId = null)
    {
        var data = await Data(await client.PostAsJsonAsync(
            "/admin/context/files/upload-url",
            new
            {
                folderId,
                fileId,
                name,
                contentType = "text/markdown",
                size = Encoding.UTF8.GetByteCount(content),
            }));
        var id = data.GetProperty("fileId").GetGuid();
        await Put(data.GetProperty("url").GetString()!, content);
        var confirm = await client.PostAsync(
            $"/admin/context/files/{id}/versions/{data.GetProperty("versionNo").GetInt32()}/confirm",
            null);
        confirm.StatusCode.ShouldBe(HttpStatusCode.OK);

        return id;
    }

    public static async Task<Guid> Folder(
        HttpClient client,
        string name,
        Guid? parentId = null)
    {
        var data = await Data(await client.PostAsJsonAsync(
            "/admin/context/folders",
            new { parentId, name }));

        return data.GetProperty("id").GetGuid();
    }

    private static async Task Put(
        string url,
        string content)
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
}
