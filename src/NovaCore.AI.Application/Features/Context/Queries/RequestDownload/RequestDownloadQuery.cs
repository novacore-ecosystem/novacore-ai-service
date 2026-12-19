using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Queries.RequestDownload;

public sealed record RequestDownloadQuery(
    Guid FileId,
    int? VersionNo) : IQuery<DownloadTicketDto>;
