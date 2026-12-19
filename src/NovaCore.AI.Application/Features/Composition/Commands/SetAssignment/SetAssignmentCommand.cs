namespace NovaCore.AI.Application.Features.Composition.Commands.SetAssignment;

public sealed record SetAssignmentCommand(
    string Application,
    string Feature,
    Guid ConfigurationId,
    int? MaxTokens,
    bool IsActive) : ICommand<ContextAssignment>;
