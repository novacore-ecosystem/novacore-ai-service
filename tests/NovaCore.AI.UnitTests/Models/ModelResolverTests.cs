using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Models.Resolution;
using NovaCore.AI.Domain.Models;
using NovaCore.AI.Domain.Models.Documents;
using NovaCore.AI.Domain.Models.Enums;
using NovaCore.AI.UnitTests.Support;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.AI.UnitTests.Models;

public sealed class ModelResolverTests
{
    private readonly FakeCatalogStore _catalog = new();
    private readonly FakePlatformStore _platform = new();
    private readonly FakeTenantStore _tenant = new();
    private readonly IPlatformCredentials _platformKeys = Substitute.For<IPlatformCredentials>();
    private readonly ModelResolver _resolver;
    private readonly ModelConfigCache _cache;

    public ModelResolverTests()
    {
        AddModel("openai", "cheap", ModelTier.Economy, ModelCapabilities.Chat);
        AddModel("openai", "mid", ModelTier.Advanced, ModelCapabilities.Chat | ModelCapabilities.Vision);
        AddModel("openai", "top", ModelTier.Premium, ModelCapabilities.Chat | ModelCapabilities.Vision);
        _platform.Settings = new PlatformModelSettings
        {
            Id = PlatformModelSettings.SingletonId,
            DefaultModelId = "openai/cheap",
            TierModels = new()
            {
                ["Economy"] = "openai/cheap",
                ["Advanced"] = "openai/mid",
                ["Premium"] = "openai/top",
            },
        };
        _platformKeys.Find("openai").Returns(new ProviderAccess("platform-key", null));

        var tenantContext = Substitute.For<ITenantContext>();
        tenantContext.TenantId.Returns(Guid.NewGuid());
        _cache = new ModelConfigCache(
            new DictionaryCache(),
            tenantContext,
            _platform,
            _catalog,
            _tenant);
        _resolver = new ModelResolver(_cache, _platformKeys);
    }

    [Fact]
    public async Task NoTenantConfig_UsesPlatformDefault()
    {
        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat"));

        resolved.ModelId.ShouldBe("openai/cheap");
        resolved.Level.ShouldBe(ConfigLevel.Platform);
        resolved.CredentialSource.ShouldBe(CredentialSource.Platform);
    }

    [Fact]
    public async Task RequestTier_PicksPlatformTierModel()
    {
        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat", Tier: ModelTier.Premium));

        resolved.ModelId.ShouldBe("openai/top");
    }

    [Fact]
    public async Task TenantDefault_BeatsPlatform()
    {
        var settings = TenantModelSettings.CreateEmpty();
        settings.Change("openai", "mid", CredentialSource.Platform, null);
        _tenant.Settings = settings;

        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat"));

        resolved.ModelId.ShouldBe("openai/mid");
        resolved.Level.ShouldBe(ConfigLevel.Tenant);
    }

    [Fact]
    public async Task FunctionOverride_BeatsTenantDefault()
    {
        var settings = TenantModelSettings.CreateEmpty();
        settings.Change("openai", "mid", CredentialSource.Platform, null);
        _tenant.Settings = settings;
        _tenant.Overrides.Add(FunctionModelOverride.Create("care", "chat", "openai", "top", CredentialSource.Platform, null));

        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat"));
        var other = await _resolver.ResolveAsync(new ModelRequest("care", "other"));

        resolved.ModelId.ShouldBe("openai/top");
        resolved.Level.ShouldBe(ConfigLevel.Function);
        other.ModelId.ShouldBe("openai/mid");
    }

    [Fact]
    public async Task WildcardFeatureOverride_AppliesToEveryFeatureOfTheApplication()
    {
        _tenant.Overrides.Add(FunctionModelOverride.Create("writer", "*", null, null, CredentialSource.Platform, ModelTier.Advanced));

        var resolved = await _resolver.ResolveAsync(new ModelRequest("writer", "anything"));

        resolved.ModelId.ShouldBe("openai/mid");
    }

    [Fact]
    public async Task DisabledModel_FailsInsteadOfSwitching()
    {
        _catalog.Models["openai/mid"].Enabled = false;
        _tenant.Overrides.Add(FunctionModelOverride.Create("care", "chat", "openai", "mid", CredentialSource.Platform, null));

        await Should.ThrowAsync<BadRequestException>(
            () => _resolver.ResolveAsync(new ModelRequest("care", "chat")));
    }

    [Fact]
    public async Task MissingCapability_Fails()
    {
        await Should.ThrowAsync<BadRequestException>(
            () => _resolver.ResolveAsync(new ModelRequest("care", "chat", ModelCapabilities.Vision)));
    }

    [Fact]
    public async Task TenantCredentialSource_NeedsAnActiveTenantKey()
    {
        var settings = TenantModelSettings.CreateEmpty();
        settings.Change("openai", "mid", CredentialSource.Tenant, null);
        _tenant.Settings = settings;

        await Should.ThrowAsync<BadRequestException>(
            () => _resolver.ResolveAsync(new ModelRequest("care", "chat")));

        _tenant.Credentials.Add(ProviderCredential.Create("openai", "cipher", "1234", null));
        await _cache.InvalidateTenantAsync();
        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat"));

        resolved.CredentialSource.ShouldBe(CredentialSource.Tenant);
    }

    [Fact]
    public async Task PlatformDefaultChange_AppliesAfterInvalidation()
    {
        await _resolver.ResolveAsync(new ModelRequest("care", "chat"));
        _platform.Settings!.DefaultModelId = "openai/mid";
        await _cache.InvalidatePlatformAsync();

        var resolved = await _resolver.ResolveAsync(new ModelRequest("care", "chat"));

        resolved.ModelId.ShouldBe("openai/mid");
    }

    [Fact]
    public async Task PlatformWithoutKey_Fails()
    {
        _platformKeys.Find("openai").Returns((ProviderAccess?)null);

        await Should.ThrowAsync<BadRequestException>(
            () => _resolver.ResolveAsync(new ModelRequest("care", "chat")));
    }

    private void AddModel(
        string provider,
        string model,
        ModelTier tier,
        ModelCapabilities capabilities)
    {
        var id = ModelDefinition.BuildId(provider, model);
        _catalog.Models[id] = new ModelDefinition
        {
            Id = id,
            Provider = provider,
            Model = model,
            Tier = tier,
            Capabilities = capabilities,
            Enabled = true,
        };
    }
}
