namespace NovaCore.AI.Application.Features.Context.Commands.CreateFolder;

public sealed record CreateFolderCommand(
    Guid? ParentId,
    string Name) : ICommand<ContextFolder>;
