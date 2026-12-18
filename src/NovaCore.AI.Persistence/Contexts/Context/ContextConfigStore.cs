using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.Persistence.Contexts.Context;

public sealed class ContextConfigStore(AiDbContext context) : IContextConfigStore
{
    public async Task<ContextConfiguration[]> ListConfigurationsAsync(CancellationToken ct = default)
        => await context.ContextConfigurations
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToArrayAsync(ct);

    public async Task<ContextConfiguration?> FindConfigurationAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextConfigurations.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<bool> ConfigurationNameTakenAsync(
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var lowered = name.ToLower();

        return await context.ContextConfigurations.AnyAsync(
            x => x.Name.ToLower() == lowered && x.Id != exceptId,
            ct);
    }

    public async Task<bool> ConfigurationInUseAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextAssignments.AnyAsync(x => x.ConfigurationId == id, ct);

    public async Task<ContextAssignment[]> ListAssignmentsAsync(CancellationToken ct = default)
        => await context.ContextAssignments
            .AsNoTracking()
            .OrderBy(x => x.Application)
            .ThenBy(x => x.Feature)
            .ToArrayAsync(ct);

    public async Task<ContextAssignment?> FindAssignmentAsync(
        string application,
        string feature,
        CancellationToken ct = default)
        => await context.ContextAssignments
            .FirstOrDefaultAsync(x => x.Application == application && x.Feature == feature, ct);

    public async Task<ContextAssignment?> FindAssignmentByIdAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextAssignments.FirstOrDefaultAsync(x => x.Id == id, ct);

    public void Add(ContextConfiguration configuration)
        => context.ContextConfigurations.Add(configuration);

    public void Add(ContextAssignment assignment)
        => context.ContextAssignments.Add(assignment);

    public void Remove(ContextConfiguration configuration)
        => context.ContextConfigurations.Remove(configuration);

    public void Remove(ContextAssignment assignment)
        => context.ContextAssignments.Remove(assignment);

    public async Task SaveAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}
