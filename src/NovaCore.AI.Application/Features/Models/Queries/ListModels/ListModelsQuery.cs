namespace NovaCore.AI.Application.Features.Models.Queries.ListModels;

public sealed record ListModelsQuery(
    bool EnabledOnly) : IQuery<ModelDefinition[]>;
