namespace NovaCore.AI.Application.Features.Models.Commands.SetOverride;

public sealed record SetOverrideCommand(
    string Application,
    string Feature,
    string? Provider,
    string? Model,
    CredentialSource Source,
    ModelTier? Tier) : ICommand<FunctionModelOverride>;
