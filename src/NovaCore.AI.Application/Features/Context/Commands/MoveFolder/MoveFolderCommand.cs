namespace NovaCore.AI.Application.Features.Context.Commands.MoveFolder;

public sealed record MoveFolderCommand(
    Guid Id,
    Guid? NewParentId) : ICommand<ContextFolder>;
