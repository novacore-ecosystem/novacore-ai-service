namespace NovaCore.AI.Application.Features.Marketplace.Commands.ApproveAccessRequest;

public sealed record ApproveAccessRequestCommand(
    Guid Id,
    string? Note) : ICommand<AccessRequest>;
