using NovaCore.AI.Application.Features.Execution.DTOs;

namespace NovaCore.AI.Application.Features.Execution.Commands.Chat;

public sealed record ChatCommand(
    string Application,
    string Feature,
    IReadOnlyList<AiMessage> Messages,
    ModelTier? Tier = null,
    ModelCapabilities Required = ModelCapabilities.Chat,
    int? MaxOutputTokens = null,
    double? Temperature = null,
    bool UseContext = false) : ICommand<ChatResult>;
