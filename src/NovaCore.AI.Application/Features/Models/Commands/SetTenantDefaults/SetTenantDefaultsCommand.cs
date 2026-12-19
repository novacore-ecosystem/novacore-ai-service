namespace NovaCore.AI.Application.Features.Models.Commands.SetTenantDefaults;

public sealed record SetTenantDefaultsCommand(
    string? Provider,
    string? Model,
    CredentialSource Source,
    ModelTier? Tier) : ICommand<TenantModelSettings>;
