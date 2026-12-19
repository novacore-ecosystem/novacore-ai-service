using NovaCore.AI.Domain.Models;
using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.UnitTests.Models;

public sealed class ModelDomainTests
{
    [Fact]
    public void Override_RequiresModelOrTier()
    {
        Should.Throw<Exception>(() => FunctionModelOverride.Create("app", "feat", null, null, CredentialSource.Platform, null));
    }

    [Fact]
    public void Override_RejectsProviderWithoutModel()
    {
        Should.Throw<Exception>(() => FunctionModelOverride.Create("app", "feat", "openai", null, CredentialSource.Platform, null));
    }

    [Fact]
    public void Override_NormalizesKeys()
    {
        var item = FunctionModelOverride.Create(" Care ", "Chat", null, null, CredentialSource.Platform, ModelTier.Standard);

        item.Application.ShouldBe("care");
        item.Feature.ShouldBe("chat");
    }

    [Fact]
    public void Credential_RejectsNonHttpBaseUrl()
    {
        Should.Throw<Exception>(() => ProviderCredential.Create("openai", "cipher", "1234", "ftp://x"));
    }

    [Fact]
    public void Credential_TrimsTrailingSlash()
    {
        var item = ProviderCredential.Create("openai", "cipher", "1234", "https://api.example.com/v1/");

        item.BaseUrl.ShouldBe("https://api.example.com/v1");
    }

    [Fact]
    public void Defaults_NeedProviderAndModelTogether()
    {
        var settings = TenantModelSettings.CreateEmpty();

        Should.Throw<Exception>(() => settings.Change("openai", null, CredentialSource.Platform, null));
    }
}
