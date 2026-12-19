using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.UpsertModel;

public sealed class UpsertModelHandler(
    IModelCatalogStore catalogStore,
    ModelConfigCache configCache) : ICommandHandler<UpsertModelCommand, ModelDefinition>
{
    public async Task<ModelDefinition> Handle(
        UpsertModelCommand request,
        CancellationToken ct = default)
    {
        var model = new ModelDefinition
        {
            Id = ModelDefinition.BuildId(request.Provider, request.Model),
            Provider = request.Provider.Trim().ToLowerInvariant(),
            Model = request.Model.Trim(),
            DisplayName = request.DisplayName,
            Tier = request.Tier,
            Capabilities = request.Capabilities,
            ContextWindow = request.ContextWindow,
            MaxOutputTokens = request.MaxOutputTokens,
            InputPricePerMillion = request.InputPricePerMillion,
            OutputPricePerMillion = request.OutputPricePerMillion,
            Enabled = request.Enabled,
        };
        await catalogStore.UpsertAsync(model, ct);
        await configCache.InvalidatePlatformAsync(ct);

        return model;
    }
}
