using System.Security.Cryptography;
using System.Text;

using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Packages;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Domain.Context.Enums;
using NovaCore.AI.Domain.Marketplace;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Commands.PublishPackage;

/// <summary>
/// Turns a draft into an immutable marketplace version
/// </summary>
public sealed class PublishPackageHandler(
    PackageDraftLookup draftLookup,
    IPackageDraftStore drafts,
    IContextStore context,
    IMarketplaceStore marketplace,
    IObjectStorage storage,
    ITenantContext tenantContext,
    ContextAuditor auditor) : ICommandHandler<PublishPackageCommand, PackageVersionDocument>
{
    public async Task<PackageVersionDocument> Handle(
        PublishPackageCommand request,
        CancellationToken ct = default)
    {
        var draftId = request.DraftId;
        var notes = request.Notes;
        var draft = await draftLookup.GetAsync(draftId, ct);
        var number = PackageVersionNumber.Parse(request.Version);
        var version = number.ToString();
        var tenantKey = tenantContext.GetKey();

        // Package record
        var package = await EnsurePackageAsync(draft, tenantKey, ct);

        // Version state
        var packageId = package.Id;
        var existing = await marketplace.FindVersionAsync(packageId, version, ct);
        if (existing is null)
            EnsureNewer(package, number);

        // Snapshot
        var manifest = await BuildManifestAsync(
            draft,
            tenantKey,
            packageId,
            version,
            ct);
        var hash = HashManifest(manifest);
        if (existing is { Status: PackageVersionStatus.Published })
        {
            if (existing.ManifestHash == hash) return existing;

            throw new ConflictException($"Version {version} is already published with different content.");
        }

        var document = new PackageVersionDocument
        {
            Id = PackageVersionDocument.BuildId(packageId, version),
            PackageId = packageId,
            Version = version,
            Notes = (notes ?? string.Empty).Trim(),
            Files = manifest,
            TotalSize = manifest.Sum(x => x.Size),
            ManifestHash = hash,
            Status = PackageVersionStatus.Publishing,
        };
        var saved = await marketplace.SaveUnpublishedVersionAsync(document, ct);
        if (!saved)
            throw new ConflictException($"Version {version} was published meanwhile.");

        // Assets, then seal
        await CopyAssetsAsync(
            draft,
            manifest,
            tenantKey,
            ct);
        await marketplace.MarkPublishedAsync(document.Id, ct);
        await UpdateLatestAsync(
            package,
            number,
            draft,
            ct);

        draft.RecordPublished(packageId, version);
        auditor.Record(
            "package.published",
            "package",
            packageId,
            version);
        await drafts.SaveAsync(ct);

        return await marketplace.FindVersionAsync(packageId, version, ct)
            ?? document;
    }

    private async Task<MarketplacePackage> EnsurePackageAsync(
        ContextPackageDraft draft,
        string tenantKey,
        CancellationToken ct)
    {
        if (draft.PackageId is null)
        {
            draft.ReservePackageId(Guid.CreateVersion7());
            await drafts.SaveAsync(ct);
        }

        var packageId = draft.PackageId!.Value;
        var package = await marketplace.FindPackageAsync(packageId, ct);
        if (package is null)
        {
            package = new MarketplacePackage
            {
                Id = packageId,
                PublisherTenantId = tenantKey,
                Status = PackageStatus.Active,
            };
            Apply(package, draft);
            await marketplace.TryAddPackageAsync(package, ct);

            package = await marketplace.FindPackageAsync(packageId, ct)
                ?? throw new ConflictException("The package could not be created.");
        }

        if (package.PublisherTenantId != tenantKey)
            throw new ForbiddenException("The package belongs to another tenant.");

        Apply(package, draft);
        await marketplace.ReplacePackageAsync(package, ct);

        return package;
    }

    private static void Apply(
        MarketplacePackage package,
        ContextPackageDraft draft)
    {
        package.Name = draft.Name;
        package.Description = draft.Description;
        package.Category = draft.Category;
        package.Tags = [.. draft.Tags];
        package.CoverUrl = draft.CoverUrl;
        package.PublisherName = draft.PublisherName;
    }

    private static void EnsureNewer(
        MarketplacePackage package,
        PackageVersionNumber number)
    {
        var hasLatest = PackageVersionNumber.TryParse(package.LatestVersion, out var latest);
        if (hasLatest && number.CompareTo(latest) <= 0)
            throw new ConflictException($"Version must be greater than {latest}.");
    }

    private async Task<List<ManifestFile>> BuildManifestAsync(
        ContextPackageDraft draft,
        string tenantKey,
        Guid packageId,
        string version,
        CancellationToken ct)
    {
        var files = await context.FindFilesAsync(draft.FileIds, ct);
        var folders = await context.ListAllFoldersAsync(ct);
        var folderPaths = folders.ToDictionary(x => x.Id, x => x.Path);
        var byId = files.ToDictionary(x => x.Id);

        var manifest = new List<ManifestFile>();
        foreach (var id in draft.FileIds)
        {
            var file = byId.GetValueOrDefault(id);
            var isUsable = file is { Status: ResourceStatus.Active, CurrentVersion: > 0 };
            if (!isUsable)
                throw new BadRequestException($"File {id} is missing or has no content.");

            var key = ContextStorageKeys.ForVersion(
                tenantKey,
                file!.Id,
                file.CurrentVersion);
            var hash = await HashObjectAsync(key, ct);
            manifest.Add(new ManifestFile
            {
                Path = BuildPath(file, folderPaths),
                Name = file.Name,
                ContentType = file.ContentType,
                Size = file.SizeBytes,
                Sha256 = hash,
                Category = file.Category,
                Tags = [.. file.Tags],
                AssetKey = MarketplaceKeys.ForAsset(
                    packageId,
                    version,
                    manifest.Count),
            });
        }

        EnsureUniquePaths(manifest);

        return manifest;
    }

    private static string BuildPath(
        ContextFile file,
        Dictionary<Guid, string> folderPaths)
    {
        var folder = file.FolderId is { } id
            ? folderPaths.GetValueOrDefault(id, string.Empty)
            : string.Empty;

        return $"{folder.Trim('/')}/{file.Name}".TrimStart('/');
    }

    private static void EnsureUniquePaths(List<ManifestFile> manifest)
    {
        var duplicate = manifest
            .GroupBy(x => x.Path, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(x => x.Count() > 1);
        if (duplicate is not null)
            throw new BadRequestException($"Two files share the path '{duplicate.Key}'.");
    }

    private async Task<string> HashObjectAsync(
        string key,
        CancellationToken ct)
    {
        await using var stream = await storage.OpenReadAsync(key, ct);
        var hash = await SHA256.HashDataAsync(stream, ct);

        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string HashManifest(IEnumerable<ManifestFile> manifest)
    {
        var lines = manifest.Select(x => string.Join(
            '|',
            x.Path,
            x.ContentType,
            x.Size,
            x.Sha256,
            x.Category,
            string.Join(',', x.Tags)));
        var text = string.Join('\n', lines);

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))
            .ToLowerInvariant();
    }

    private async Task CopyAssetsAsync(
        ContextPackageDraft draft,
        List<ManifestFile> manifest,
        string tenantKey,
        CancellationToken ct)
    {
        var files = await context.FindFilesAsync(draft.FileIds, ct);
        var byId = files.ToDictionary(x => x.Id);
        for (var i = 0; i < manifest.Count; i++)
        {
            var file = byId[draft.FileIds[i]];
            var source = ContextStorageKeys.ForVersion(
                tenantKey,
                file.Id,
                file.CurrentVersion);
            await storage.CopyAsync(
                source,
                manifest[i].AssetKey,
                ct);
        }
    }

    private async Task UpdateLatestAsync(
        MarketplacePackage package,
        PackageVersionNumber number,
        ContextPackageDraft draft,
        CancellationToken ct)
    {
        var fresh = await marketplace.FindPackageAsync(package.Id, ct) ?? package;
        var isNewest = !PackageVersionNumber.TryParse(fresh.LatestVersion, out var latest)
            || number.CompareTo(latest) > 0;
        if (!isNewest) return;

        Apply(fresh, draft);
        fresh.LatestVersion = number.ToString();
        await marketplace.ReplacePackageAsync(fresh, ct);
    }
}
