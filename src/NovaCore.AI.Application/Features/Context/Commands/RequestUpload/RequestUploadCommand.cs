using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.RequestUpload;

public sealed record RequestUploadCommand(
    Guid? FolderId,
    Guid? FileId,
    string Name,
    string ContentType,
    long Size,
    string? IdempotencyKey) : ICommand<UploadTicketDto>;
