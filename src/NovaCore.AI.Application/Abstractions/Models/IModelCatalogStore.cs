namespace NovaCore.AI.Application.Abstractions.Models;

public interface IModelCatalogStore
{
    /// <summary>
    /// Lists catalog models
    /// </summary>
    /// <param name="enabledOnly">Only models that can be selected</param>
    /// <returns>A collection of models</returns>
    Task<ModelDefinition[]> ListAsync(
        bool enabledOnly,
        CancellationToken ct = default);

    /// <summary>
    /// Finds a model by catalog id
    /// </summary>
    /// <param name="id">Catalog id</param>
    /// <returns>The model, or null</returns>
    Task<ModelDefinition?> FindAsync(
        string id,
        CancellationToken ct = default);

    /// <summary>
    /// Inserts or replaces a model
    /// </summary>
    /// <param name="model">Model</param>
    Task UpsertAsync(
        ModelDefinition model,
        CancellationToken ct = default);
}
