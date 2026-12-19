using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.SetPlatformDefaults;

public sealed class SetPlatformDefaultsHandler(
    IModelCatalogStore catalogStore,
    IPlatformSettingsStore platformStore,
    ModelConfigCache configCache) : ICommandHandler<SetPlatformDefaultsCommand, PlatformModelSettings>
{
    public async Task<PlatformModelSettings> Handle(
        SetPlatformDefaultsCommand request,
        CancellationToken ct = default)
    {
        var referenced = request.TierModels.Values
            .Append(request.DefaultModelId)
            .Distinct()
            .ToArray();
        foreach (var id in referenced)
        {
            var model = await catalogStore.FindAsync(id, ct)
                ?? throw new BadRequestException($"Model '{id}' is not in the catalog.");
            if (!model.Enabled)
                throw new BadRequestException($"Model '{id}' is disabled.");
        }

        var settings = await platformStore.GetAsync(ct)
            ?? new PlatformModelSettings
            {
                Id = PlatformModelSettings.SingletonId,
            };
        settings.DefaultModelId = request.DefaultModelId;
        settings.TierModels = request.TierModels;
        await platformStore.SaveAsync(settings, ct);
        await configCache.InvalidatePlatformAsync(ct);

        return settings;
    }
}
