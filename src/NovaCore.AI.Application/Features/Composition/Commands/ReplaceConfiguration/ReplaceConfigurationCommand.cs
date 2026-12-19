namespace NovaCore.AI.Application.Features.Composition.Commands.ReplaceConfiguration;

public sealed record ReplaceConfigurationCommand(
    Guid Id,
    string Name,
    string? Description,
    IReadOnlyCollection<ContextSelector> Selectors) : ICommand<ContextConfiguration>;
