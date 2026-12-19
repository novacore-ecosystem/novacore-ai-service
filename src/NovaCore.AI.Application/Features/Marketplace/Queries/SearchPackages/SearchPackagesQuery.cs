namespace NovaCore.AI.Application.Features.Marketplace.Queries.SearchPackages;

public sealed record SearchPackagesQuery(
    MarketplaceSearchCriteria Criteria,
    bool MineOnly) : IQuery<PaginatedResult<PackageSummaryDto>>;
