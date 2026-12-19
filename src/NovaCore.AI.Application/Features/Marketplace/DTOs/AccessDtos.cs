using NovaCore.AI.Domain.Marketplace;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Marketplace.DTOs;

public sealed record AccessRequestDto(
    Guid Id,
    Guid PackageId,
    string RequesterName,
    string Message,
    AccessRequestStatus Status,
    string DecisionNote,
    DateTime CreatedAt,
    DateTime? DecidedAt,
    bool IsIncoming)
{
    public static AccessRequestDto From(
        AccessRequest x,
        string tenantKey)
        => new(
            x.Id,
            x.PackageId,
            x.RequesterName,
            x.Message,
            x.Status,
            x.DecisionNote,
            x.CreatedAt,
            x.DecidedAt,
            x.PublisherTenantId == tenantKey);
}

public sealed record PackageImportDto(
    Guid Id,
    Guid PackageId,
    string Version,
    string PackageName,
    Guid FolderId,
    int FileCount,
    DateTime ImportedAt)
{
    public static PackageImportDto From(ContextPackageImport x)
        => new(
            x.Id,
            x.PackageId,
            x.Version,
            x.PackageName,
            x.FolderId,
            x.FileCount,
            x.CreatedAt);
}
