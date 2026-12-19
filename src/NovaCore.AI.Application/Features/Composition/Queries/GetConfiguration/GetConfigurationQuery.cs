namespace NovaCore.AI.Application.Features.Composition.Queries.GetConfiguration;

public sealed record GetConfigurationQuery(
    Guid Id) : IQuery<ContextConfiguration>;
