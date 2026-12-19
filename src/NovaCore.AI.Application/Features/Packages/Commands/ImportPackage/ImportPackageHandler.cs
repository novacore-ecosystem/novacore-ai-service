using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Common.Tenancy;
using NovaCore.AI.Domain.Marketplace;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Commands.ImportPackage;

/// <summary>
/// Clones a package version into the tenant's own namespace
/// </summary>
/// <remarks>
/// Files, versions and folders are new records with new storage objects; nothing refers to the publisher. Metadata is saved in one step after every copy, and ids come from the import key so a retry reuses the same objects.
/// </remarks>
public sealed class ImportPackageHandler(
    IMarketplaceStore marketplace,
    IPackageImportStore imports,
    IContextStore context,
    IObjectStorage storage,
    ITenantContext tenantContext,
    ICurrentUserService user,
    ContextAuditor auditor) : ICommandHandler<ImportPackageCommand, ContextPackageImport>
{
    public async Task<ContextPackageImport> Handle(
        ImportPackageCommand request,
        CancellationToken ct = default)
    {
        var packageId = request.PackageId;
        var version = request.Version;
        var tenantKey = tenantContext.GetKey();

        // Existing import
        var existing = await imports.FindAsync(packageId, version, ct);
        if (existing is not null) return existing;

        // Access
        var package = await marketplace.FindPackageAsync(packageId, ct)
            ?? throw new NotFoundException(nameof(MarketplacePackage), packageId);
        if (package.PublisherTenantId == tenantKey)
            throw new BadRequestException("A package cannot be imported by its own publisher.");

        var access = await marketplace.FindOpenRequestAsync(packageId, tenantKey, ct);
        var isApproved = access is { Status: AccessRequestStatus.Approved };
        if (!isApproved)
            throw new ForbiddenException("Access to this package was not approved.");

        if (package.Status != PackageStatus.Active)
            throw new ConflictException("The package was withdrawn.");

        var document = await marketplace.FindVersionAsync(packageId, version, ct);
        if (document is not { Status: PackageVersionStatus.Published })
            throw new NotFoundException(nameof(PackageVersionDocument), version);

        // Clone
        var key = $"{tenantKey}:{packageId:N}:{version}";
        var root = await CreateRootFolderAsync(package, version, ct);
        var folders = new Dictionary<string, ContextFolder>(StringComparer.OrdinalIgnoreCase);
        var count = 0;
        foreach (var item in document.Files)
        {
            await CloneFileAsync(
                item,
                root,
                folders,
                tenantKey,
                $"{packageId:N}@{version}",
                $"{key}:{count}",
                ct);
            count++;
        }

        var import = ContextPackageImport.Create(
            packageId,
            version,
            package.Name,
            root.Id,
            count,
            user.GetUserId());
        imports.Add(import);
        auditor.Record(
            "package.imported",
            "package",
            packageId,
            $"{version}, {count} files");

        return await SaveAsync(
            import,
            packageId,
            version,
            ct);
    }

    private async Task<ContextPackageImport> SaveAsync(
        ContextPackageImport import,
        Guid packageId,
        string version,
        CancellationToken ct)
    {
        try
        {
            await context.SaveAsync(ct);

            return import;
        }
        catch (Exception)
        {
            // A concurrent import of the same version may have won
            context.Reset();
            var winner = await imports.FindAsync(packageId, version, ct);
            if (winner is null) throw;

            return winner;
        }
    }

    private async Task<ContextFolder> CreateRootFolderAsync(
        MarketplacePackage package,
        string version,
        CancellationToken ct)
    {
        var baseName = SafeName($"{package.Name} {version}");
        var taken = await context.FolderNameTakenAsync(
            null,
            baseName,
            null,
            ct);
        var name = taken
            ? $"{baseName[..Math.Min(baseName.Length, 180)]} ({package.Id.ToString("N")[..6]})"
            : baseName;
        var folder = ContextFolder.Create(null, name);
        context.Add(folder);

        return folder;
    }

    private async Task CloneFileAsync(
        ManifestFile item,
        ContextFolder root,
        Dictionary<string, ContextFolder> folders,
        string tenantKey,
        string source,
        string idKey,
        CancellationToken ct)
    {
        var segments = item.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var parent = root;
        var path = string.Empty;
        foreach (var segment in segments[..^1])
        {
            path = $"{path}/{segment}";
            if (!folders.TryGetValue(path, out var folder))
            {
                folder = ContextFolder.Create(parent, segment);
                context.Add(folder);
                folders[path] = folder;
            }

            parent = folder;
        }

        var fileId = StableId(idKey);
        var storageKey = ContextStorageKeys.ForVersion(
            tenantKey,
            fileId,
            1);
        await storage.CopyAsync(
            item.AssetKey,
            storageKey,
            ct);

        var file = ContextFile.CreateImported(
            fileId,
            parent.Id,
            segments[^1],
            item.ContentType,
            item.Size,
            item.Category,
            item.Tags,
            source);
        context.Add(file);
        context.Add(ContextFileVersion.CreateCommitted(
            fileId,
            1,
            storageKey,
            item.ContentType,
            item.Size,
            user.GetUserId()));
    }

    private static Guid StableId(string text)
    {
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text));

        return new Guid(hash.AsSpan(0, 16));
    }

    private static string SafeName(string text)
    {
        var clean = new string([.. text.Select(x => char.IsControl(x) || x is '/' or '\\' ? '-' : x)]).Trim();
        clean = clean.Length > 190 ? clean[..190] : clean;

        return clean is "" or "." or ".." ? "package" : clean;
    }
}
