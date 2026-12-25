using System.Net;
using System.Text;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Infrastructure.ExternalApis.OpenAi;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.AI.UnitTests.Models;

public sealed class OpenAiServiceTests
{
    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public HttpRequestMessage? Seen { get; private set; }
        public string? SeenBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Seen = request;
            SeenBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            return new HttpResponseMessage(status)
            {
                RequestMessage = request,
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            };
        }
    }

    private static OpenAiService Provider(StubHandler handler)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory
            .CreateClient(OpenAiConstants.ClientName)
            .Returns(new HttpClient(handler));

        return new OpenAiService(factory);
    }

    private static readonly AiProviderRequest _request = new(
        "gpt-test",
        [new AiMessage("user", "hello")],
        100,
        null);

    [Fact]
    public async Task Chat_SendsBearerKeyToTheConfiguredBaseUrlAndParsesUsage()
    {
        var handler = new StubHandler(
            HttpStatusCode.OK,
            """{"choices":[{"message":{"role":"assistant","content":"hi"}}],"usage":{"prompt_tokens":7,"completion_tokens":2}}""");
        var provider = Provider(handler);

        var result = await provider.ChatAsync(_request, new ProviderAccess("sk-1", "https://llm.example.com/v1/"));

        result.Content.ShouldBe("hi");
        result.InputTokens.ShouldBe(7);
        result.OutputTokens.ShouldBe(2);
        handler.Seen!.RequestUri!.ToString().ShouldBe("https://llm.example.com/v1/chat/completions");
        handler.Seen.Headers.Authorization!.Parameter.ShouldBe("sk-1");
        handler.SeenBody!.ShouldContain("\"max_tokens\":100");
        handler.SeenBody!.ShouldNotContain("temperature");
    }

    [Fact]
    public async Task Chat_ReportsProviderFailureWithoutLeakingTheKey()
    {
        var provider = Provider(new StubHandler(HttpStatusCode.Unauthorized, "{}"));

        var error = await Should.ThrowAsync<BadRequestException>(
            () => provider.ChatAsync(_request, new ProviderAccess("sk-leak", null)));

        error.Message.ShouldNotContain("sk-leak");
    }
}
