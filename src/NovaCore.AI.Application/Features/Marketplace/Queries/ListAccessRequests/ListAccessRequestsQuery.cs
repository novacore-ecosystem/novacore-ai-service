namespace NovaCore.AI.Application.Features.Marketplace.Queries.ListAccessRequests;

public sealed record ListAccessRequestsQuery(
    bool Incoming,
    AccessRequestStatus? Status,
    int Page,
    int PageSize) : IQuery<PaginatedResult<AccessRequest>>;
