namespace NovaCore.AI.Application.Features.Marketplace.Queries.GetPackage;

public sealed record GetPackageQuery(Guid PackageId) : IQuery<PackageDetailDto>;
