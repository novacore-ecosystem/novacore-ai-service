namespace NovaCore.AI.Application.Features.Models.Queries.ListCredentials;

public sealed class ListCredentialsHandler(
    ITenantModelConfigStore store) : IQueryHandler<ListCredentialsQuery, ProviderCredential[]>
{
    public async Task<ProviderCredential[]> Handle(
        ListCredentialsQuery request,
        CancellationToken ct = default)
    {
        return await store.ListCredentialsAsync(ct);
    }
}
