using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.Application.Abstractions.Composition;

public interface IContextConfigStore
{
    Task<ContextConfiguration[]> ListConfigurationsAsync(CancellationToken ct = default);

    Task<ContextConfiguration?> FindConfigurationAsync(
        Guid id,
        CancellationToken ct = default);

    Task<bool> ConfigurationNameTakenAsync(
        string name,
        Guid? exceptId,
        CancellationToken ct = default);

    Task<bool> ConfigurationInUseAsync(
        Guid id,
        CancellationToken ct = default);

    Task<ContextAssignment[]> ListAssignmentsAsync(CancellationToken ct = default);

    Task<ContextAssignment?> FindAssignmentAsync(
        string application,
        string feature,
        CancellationToken ct = default);

    Task<ContextAssignment?> FindAssignmentByIdAsync(
        Guid id,
        CancellationToken ct = default);

    void Add(ContextConfiguration configuration);
    void Add(ContextAssignment assignment);
    void Remove(ContextConfiguration configuration);
    void Remove(ContextAssignment assignment);

    Task SaveAsync(CancellationToken ct = default);
}
