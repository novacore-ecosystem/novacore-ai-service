using NovaCore.AI.Domain.Context;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Context.DTOs;

public sealed record FolderDto(
    Guid Id,
    Guid? ParentId,
    string Name,
    string Path,
    DateTime UpdatedAt)
{
    public static FolderDto From(ContextFolder x)
        => new(
            x.Id,
            x.ParentId,
            x.Name,
            x.Path,
            x.UpdatedAt);
}

public sealed record FolderNodeDto(
    Guid Id,
    string Name,
    List<FolderNodeDto> Children);

public sealed record FileDto(
    Guid Id,
    Guid? FolderId,
    string Name,
    string ContentType,
    long SizeBytes,
    ResourceStatus Status,
    int CurrentVersion,
    string Category,
    List<string> Tags,
    string SourcePackage,
    DateTime UpdatedAt)
{
    public static FileDto From(ContextFile x)
        => new(
            x.Id,
            x.FolderId,
            x.Name,
            x.ContentType,
            x.SizeBytes,
            x.Status,
            x.CurrentVersion,
            x.Category,
            x.Tags,
            x.SourcePackage,
            x.UpdatedAt);
}

public sealed record VersionDto(
    int VersionNo,
    VersionStatus Status,
    long SizeBytes,
    string ContentType,
    DateTime? CommittedAt,
    Guid? CreatedBy)
{
    public static VersionDto From(ContextFileVersion x)
        => new(
            x.VersionNo,
            x.Status,
            x.SizeBytes,
            x.ContentType,
            x.CommittedAt,
            x.CreatedBy);
}

public sealed record UploadTicketDto(
    Guid FileId,
    int VersionNo,
    string Url,
    Dictionary<string, string> Headers,
    DateTime ExpiresAt);

public sealed record DownloadTicketDto(
    string Url,
    DateTime ExpiresAt);

public sealed record BrowseDto(
    FolderDto? Folder,
    List<FolderDto> Breadcrumb,
    List<FolderDto> Folders,
    List<FileDto> Files);

public sealed record BulkItem(
    Guid Id,
    bool IsFolder);

public sealed record BulkItemResult(
    Guid Id,
    bool IsFolder,
    bool Success,
    string? Error);

public sealed record UploadInput(
    Guid? FolderId,
    Guid? FileId,
    string Name,
    string ContentType,
    long Size,
    string? IdempotencyKey);
