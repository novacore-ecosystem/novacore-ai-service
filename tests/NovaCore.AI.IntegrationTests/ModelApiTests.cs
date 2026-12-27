using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace NovaCore.AI.IntegrationTests;

public sealed class ModelApiTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    private static readonly string[] _all =
    [
        "ai-service:models:view",
        "ai-service:models:update",
        "ai-service:configs:view",
        "ai-service:configs:update", "ai-service:configs:delete",
        "ai-service:executions:execute",
    ];

    private HttpClient Client(params string[] permissions)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TestTokens.Create(permissions));

        return client;
    }

    [Fact]
    public async Task Request_WithoutToken_IsRejected()
    {
        var response = await factory.CreateClient().GetAsync("/admin/ai-models");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Request_WithoutPermission_IsForbidden()
    {
        var response = await Client("ai-service:configs:view").PutAsJsonAsync(
            "/admin/ai-config/defaults",
            new { provider = "mock", model = "mock-small", credentialSource = "Platform" });

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Chat_WithoutExecutePermission_IsForbidden()
    {
        var response = await Client("ai-service:configs:view").PostAsJsonAsync("/internal/ai/chat", ChatBody("care"));

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Chat_UsesPlatformDefaultUntilAFunctionOverrideExists()
    {
        var client = Client(_all);

        var before = await Chat(client, "cs-first");
        var set = await client.PutAsJsonAsync(
            "/admin/ai-config/overrides",
            new { application = "cs-first", feature = "chat", provider = "mock", model = "mock-large", credentialSource = "Platform" });
        var after = await Chat(client, "cs-first");

        set.StatusCode.ShouldBe(HttpStatusCode.OK);
        before.ShouldContain("mock/mock-small");
        before.ShouldContain("Platform");
        after.ShouldContain("mock/mock-large");
    }

    [Fact]
    public async Task Credential_IsStoredEncryptedAndNeverReturned()
    {
        var client = Client(_all);

        var put = await client.PutAsJsonAsync(
            "/admin/ai-config/credentials/openai",
            new { secret = "sk-very-secret-1234" });
        var list = await client.GetStringAsync("/admin/ai-config/credentials");

        put.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await put.Content.ReadAsStringAsync()).ShouldNotContain("very-secret");
        list.ShouldNotContain("very-secret");
        list.ShouldContain("1234");
    }

    [Fact]
    public async Task TenantCredentialSource_FailsWithoutKeyAndDoesNotFallBack()
    {
        var client = Client(_all);
        await client.PutAsJsonAsync(
            "/admin/ai-config/overrides",
            new { application = "cs-nokey", feature = "chat", provider = "mock", model = "mock-large", credentialSource = "Tenant" });

        var response = await client.PostAsJsonAsync("/internal/ai/chat", ChatBody("cs-nokey"));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PlatformDefaultChange_TakesEffectWithoutRestart()
    {
        var client = Client(_all);
        var none = new Dictionary<string, string>();

        try
        {
            var put = await client.PutAsJsonAsync(
                "/admin/ai-models/platform-defaults",
                new { defaultModelId = "mock/mock-large", tierModels = none });
            var result = await Chat(client, "cs-platform");

            put.StatusCode.ShouldBe(HttpStatusCode.OK, await put.Content.ReadAsStringAsync());
            result.ShouldContain("mock/mock-large");
        }
        finally
        {
            await client.PutAsJsonAsync(
                "/admin/ai-models/platform-defaults",
                new { defaultModelId = "mock/mock-small", tierModels = none });
        }
    }

    private static object ChatBody(string application)
        => new
        {
            application,
            feature = "chat",
            messages = new[] { new { role = "user", content = "ping" } },
        };

    private static async Task<string> Chat(HttpClient client, string application)
    {
        var response = await client.PostAsJsonAsync("/internal/ai/chat", ChatBody(application));
        var text = await response.Content.ReadAsStringAsync();
        response.StatusCode.ShouldBe(HttpStatusCode.OK, text);

        return JsonDocument.Parse(text).RootElement.GetProperty("data").ToString();
    }
}
