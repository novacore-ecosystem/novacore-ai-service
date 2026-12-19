namespace NovaCore.AI.Application.Features.Context.Commands.RenameFile;

public sealed record RenameFileCommand(
    Guid Id,
    string Name) : ICommand<ContextFile>;
