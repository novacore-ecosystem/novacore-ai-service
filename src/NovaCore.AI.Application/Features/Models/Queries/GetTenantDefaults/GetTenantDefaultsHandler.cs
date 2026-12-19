namespace NovaCore.AI.Application.Features.Models.Queries.GetTenantDefaults;

public sealed class GetTenantDefaultsHandler(
    ITenantModelConfigStore store) : IQueryHandler<GetTenantDefaultsQuery, TenantModelSettings>
{
    public async Task<TenantModelSettings> Handle(
        GetTenantDefaultsQuery request,
        CancellationToken ct = default)
    {
        return await store.GetSettingsAsync(ct)
            ?? TenantModelSettings.CreateEmpty();
    }
}
