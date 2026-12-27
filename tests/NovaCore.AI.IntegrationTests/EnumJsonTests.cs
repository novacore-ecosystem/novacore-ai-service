using System.Net;
using System.Net.Http.Json;

using NovaCore.AI.IntegrationTests.Support;

namespace NovaCore.AI.IntegrationTests;

public sealed class EnumJsonTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    [Fact]
    public async Task Enums_AreReturnedAsNames()
    {
        var client = TestApi.Client(factory.CreateClient(), "ai-service:models:view");

        var data = await TestApi.Data(await client.GetAsync("/admin/ai-models"));

        data[0].GetProperty("tier").ValueKind.ShouldBe(System.Text.Json.JsonValueKind.String);
    }

    [Fact]
    public async Task Enums_SentAsNumbers_AreRejected()
    {
        var client = TestApi.Client(factory.CreateClient(), "ai-service:configs:update", "ai-service:configs:delete");

        var response = await client.PutAsJsonAsync(
            "/admin/ai-config/defaults",
            new { tier = 1, credentialSource = 1 });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
