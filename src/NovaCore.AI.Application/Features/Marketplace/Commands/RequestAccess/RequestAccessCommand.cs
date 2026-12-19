namespace NovaCore.AI.Application.Features.Marketplace.Commands.RequestAccess;

public sealed record RequestAccessCommand(
    Guid PackageId,
    string RequesterName,
    string? Message) : ICommand<AccessRequest>;
