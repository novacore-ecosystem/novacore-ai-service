namespace NovaCore.AI.Application.Features.Models.Queries.GetPlatformDefaults;

public sealed class GetPlatformDefaultsHandler(
    IPlatformSettingsStore platformStore) : IQueryHandler<GetPlatformDefaultsQuery, PlatformModelSettings>
{
    public async Task<PlatformModelSettings> Handle(
        GetPlatformDefaultsQuery request,
        CancellationToken ct = default)
    {
        return await platformStore.GetAsync(ct)
            ?? throw new NotFoundException(nameof(PlatformModelSettings), PlatformModelSettings.SingletonId);
    }
}
