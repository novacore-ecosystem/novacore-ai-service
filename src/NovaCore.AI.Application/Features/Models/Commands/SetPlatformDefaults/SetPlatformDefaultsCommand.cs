namespace NovaCore.AI.Application.Features.Models.Commands.SetPlatformDefaults;

public sealed record SetPlatformDefaultsCommand(
    string DefaultModelId,
    Dictionary<string, string> TierModels) : ICommand<PlatformModelSettings>;
