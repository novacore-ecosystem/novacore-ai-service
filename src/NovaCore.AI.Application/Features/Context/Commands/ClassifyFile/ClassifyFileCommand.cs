namespace NovaCore.AI.Application.Features.Context.Commands.ClassifyFile;

public sealed record ClassifyFileCommand(
    Guid Id,
    string? Category,
    IEnumerable<string>? Tags) : ICommand<ContextFile>;
