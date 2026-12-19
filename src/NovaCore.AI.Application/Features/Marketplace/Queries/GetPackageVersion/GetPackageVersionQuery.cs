namespace NovaCore.AI.Application.Features.Marketplace.Queries.GetPackageVersion;

public sealed record GetPackageVersionQuery(
    Guid PackageId,
    string Version) : IQuery<PackageVersionDto>;
