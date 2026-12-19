namespace NovaCore.AI.Application.Features.Models.Commands.UpsertModel;

public sealed record UpsertModelCommand(
    string Provider,
    string Model,
    string DisplayName,
    ModelTier Tier,
    ModelCapabilities Capabilities,
    int ContextWindow,
    int MaxOutputTokens,
    decimal InputPricePerMillion,
    decimal OutputPricePerMillion,
    bool Enabled) : ICommand<ModelDefinition>;
