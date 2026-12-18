using NovaCore.AI.Application.Abstractions.Composition;

namespace NovaCore.AI.Application.Composition;

public sealed class ContextConfigService(
    IContextConfigStore store,
    IContextStore contextStore,
    ContextAuditor auditor)
{
    #region Configurations

    // Reusable rule sets

    public Task<ContextConfiguration[]> ListAsync(CancellationToken ct = default)
        => store.ListConfigurationsAsync(ct);

    public async Task<ContextConfiguration> GetAsync(
        Guid id,
        CancellationToken ct = default)
        => await store.FindConfigurationAsync(id, ct)
            ?? throw new NotFoundException(nameof(ContextConfiguration), id);

    public async Task<ContextConfiguration> CreateAsync(
        string name,
        string? description,
        IEnumerable<ContextSelector> selectors,
        CancellationToken ct = default)
    {
        await EnsureNameFreeAsync(
            name,
            null,
            ct);
        await EnsureTargetsExistAsync(selectors, ct);
        var configuration = ContextConfiguration.Create(
            name,
            description,
            selectors);
        store.Add(configuration);
        auditor.Record(
            "configuration.created",
            "configuration",
            configuration.Id,
            configuration.Name);
        await store.SaveAsync(ct);

        return configuration;
    }

    public async Task<ContextConfiguration> ReplaceAsync(
        Guid id,
        string name,
        string? description,
        IEnumerable<ContextSelector> selectors,
        CancellationToken ct = default)
    {
        var configuration = await GetAsync(id, ct);
        await EnsureNameFreeAsync(
            name,
            id,
            ct);
        await EnsureTargetsExistAsync(selectors, ct);
        configuration.Replace(
            name,
            description,
            selectors);
        auditor.Record(
            "configuration.changed",
            "configuration",
            id,
            $"v{configuration.Version}");
        await store.SaveAsync(ct);

        return configuration;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var configuration = await GetAsync(id, ct);
        var inUse = await store.ConfigurationInUseAsync(id, ct);
        if (inUse)
            throw new ConflictException("The configuration is assigned; remove its assignments first.");

        store.Remove(configuration);
        auditor.Record(
            "configuration.deleted",
            "configuration",
            id,
            configuration.Name);
        await store.SaveAsync(ct);
    }

    #endregion

    #region Assignments

    // Explicit activation of a configuration for an application feature

    public Task<ContextAssignment[]> ListAssignmentsAsync(CancellationToken ct = default)
        => store.ListAssignmentsAsync(ct);

    public async Task<ContextAssignment> AssignAsync(
        string application,
        string feature,
        Guid configurationId,
        int? maxTokens,
        bool isActive,
        CancellationToken ct = default)
    {
        await GetAsync(configurationId, ct);
        var app = application.Trim().ToLowerInvariant();
        var feat = feature.Trim().ToLowerInvariant();
        var existing = await store.FindAssignmentAsync(app, feat, ct);
        var assignment = existing ?? ContextAssignment.Create(
            application,
            feature,
            configurationId,
            maxTokens);
        if (existing is not null)
            assignment.Change(
                configurationId,
                maxTokens,
                isActive);
        else
        {
            store.Add(assignment);
            if (!isActive)
                assignment.Change(
                    configurationId,
                    maxTokens,
                    false);
        }

        auditor.Record(
            "assignment.set",
            "assignment",
            assignment.Id,
            $"{app}/{feat}");
        await store.SaveAsync(ct);

        return assignment;
    }

    public async Task UnassignAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var assignment = await store.FindAssignmentByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(ContextAssignment), id);
        store.Remove(assignment);
        auditor.Record(
            "assignment.removed",
            "assignment",
            id,
            $"{assignment.Application}/{assignment.Feature}");
        await store.SaveAsync(ct);
    }

    #endregion

    private async Task EnsureTargetsExistAsync(
        IEnumerable<ContextSelector> selectors,
        CancellationToken ct)
    {
        foreach (var selector in selectors)
        {
            if (selector.Kind == SelectorKind.Folder)
            {
                var folder = await contextStore.FindFolderAsync(selector.TargetId ?? Guid.Empty, ct);
                if (folder is null || folder.Status != Domain.Context.Enums.ResourceStatus.Active)
                    throw new BadRequestException($"Folder {selector.TargetId} does not exist.");
            }

            if (selector.Kind == SelectorKind.File)
            {
                var file = await contextStore.FindFileAsync(selector.TargetId ?? Guid.Empty, ct);
                if (file is null || file.Status != Domain.Context.Enums.ResourceStatus.Active)
                    throw new BadRequestException($"File {selector.TargetId} does not exist.");
            }
        }
    }

    private async Task EnsureNameFreeAsync(
        string name,
        Guid? exceptId,
        CancellationToken ct)
    {
        var taken = await store.ConfigurationNameTakenAsync(name.Trim(), exceptId, ct);
        if (taken)
            throw new ConflictException($"A configuration named '{name.Trim()}' already exists.");
    }
}
