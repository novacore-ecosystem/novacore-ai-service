namespace NovaCore.AI.Application.Features.Context.Commands.ConfirmUpload;

public sealed record ConfirmUploadCommand(
    Guid FileId,
    int VersionNo) : ICommand<ContextFile>;
