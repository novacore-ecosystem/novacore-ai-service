using NovaCore.AI.Domain.Marketplace;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.DTOs;

public sealed record PackageDraftInput(
    string Name,
    string? Description,
    string? Category,
    List<string>? Tags,
    string? CoverUrl,
    string PublisherName,
    List<Guid> FileIds);

public sealed record PackageDraftDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    List<string> Tags,
    string CoverUrl,
    string PublisherName,
    List<Guid> FileIds,
    Guid? PackageId,
    string LastVersion,
    DateTime UpdatedAt)
{
    public static PackageDraftDto From(ContextPackageDraft x)
        => new(
            x.Id,
            x.Name,
            x.Description,
            x.Category,
            x.Tags,
            x.CoverUrl,
            x.PublisherName,
            x.FileIds,
            x.PackageId,
            x.LastVersion,
            x.UpdatedAt);
}

public sealed record PackageSummaryDto(
    Guid Id,
    string Name,
    string Description,
    string Category,
    List<string> Tags,
    string CoverUrl,
    string PublisherName,
    string LatestVersion,
    PackageStatus Status,
    bool IsOwn)
{
    public static PackageSummaryDto From(
        MarketplacePackage x,
        string tenantKey)
        => new(
            x.Id,
            x.Name,
            x.Description,
            x.Category,
            x.Tags,
            x.CoverUrl,
            x.PublisherName,
            x.LatestVersion,
            x.Status,
            x.PublisherTenantId == tenantKey);
}

public sealed record ManifestFileDto(
    string Path,
    string Name,
    string ContentType,
    long Size,
    string Sha256,
    string Category,
    List<string> Tags)
{
    public static ManifestFileDto From(ManifestFile x)
        => new(
            x.Path,
            x.Name,
            x.ContentType,
            x.Size,
            x.Sha256,
            x.Category,
            x.Tags);
}

public sealed record PackageVersionDto(
    string Version,
    string Notes,
    long TotalSize,
    int FileCount,
    DateTime PublishedAt,
    List<ManifestFileDto>? Files)
{
    public static PackageVersionDto From(
        PackageVersionDocument x,
        bool withFiles)
        => new(
            x.Version,
            x.Notes,
            x.TotalSize,
            x.Files.Count,
            x.UpdatedAt,
            withFiles ? [.. x.Files.Select(ManifestFileDto.From)] : null);
}

public sealed record PackageDetailDto(
    PackageSummaryDto Package,
    List<PackageVersionDto> Versions);
