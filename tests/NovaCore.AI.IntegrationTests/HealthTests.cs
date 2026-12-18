using System.Net;

namespace NovaCore.AI.IntegrationTests;

public sealed class HealthTests(AiApiFactory factory) : IClassFixture<AiApiFactory>
{
    [Fact]
    public async Task Health_ReportsBothDatabasesReachable()
    {
        await factory.CreateDatabaseAsync();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.ShouldBe(HttpStatusCode.OK, body);
        body.ShouldBe("Healthy");
    }
}
