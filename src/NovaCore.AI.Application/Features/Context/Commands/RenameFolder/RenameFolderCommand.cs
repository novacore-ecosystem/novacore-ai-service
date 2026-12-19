namespace NovaCore.AI.Application.Features.Context.Commands.RenameFolder;

public sealed record RenameFolderCommand(
    Guid Id,
    string Name) : ICommand<ContextFolder>;
