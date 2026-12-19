namespace NovaCore.AI.Application.Features.Context.Commands.MoveFile;

public sealed record MoveFileCommand(
    Guid Id,
    Guid? FolderId) : ICommand<ContextFile>;
