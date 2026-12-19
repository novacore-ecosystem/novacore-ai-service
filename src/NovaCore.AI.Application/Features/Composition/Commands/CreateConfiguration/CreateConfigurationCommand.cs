namespace NovaCore.AI.Application.Features.Composition.Commands.CreateConfiguration;

public sealed record CreateConfigurationCommand(
    string Name,
    string? Description,
    IReadOnlyCollection<ContextSelector> Selectors) : ICommand<ContextConfiguration>;
