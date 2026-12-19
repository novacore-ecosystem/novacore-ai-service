namespace NovaCore.AI.Application.Features.Marketplace.Commands.RejectAccessRequest;

public sealed record RejectAccessRequestCommand(
    Guid Id,
    string? Note) : ICommand<AccessRequest>;
