using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.SetModelEnabled;

public sealed class SetModelEnabledHandler(
    IModelCatalogStore catalogStore,
    ModelConfigCache configCache) : ICommandHandler<SetModelEnabledCommand>
{
    public async Task Handle(
        SetModelEnabledCommand request,
        CancellationToken ct = default)
    {
        var model = await catalogStore.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ModelDefinition), request.Id);
        model.Enabled = request.Enabled;
        model.Touch();
        await catalogStore.UpsertAsync(model, ct);
        await configCache.InvalidatePlatformAsync(ct);
    }
}
