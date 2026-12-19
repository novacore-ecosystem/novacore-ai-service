namespace NovaCore.AI.Application.Features.Marketplace.Commands.CancelAccessRequest;

public sealed record CancelAccessRequestCommand(
    Guid Id) : ICommand<AccessRequest>;
