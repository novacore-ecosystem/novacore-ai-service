namespace NovaCore.AI.Application.Features.Packages.Commands.UpdatePackageDraft;

public sealed record UpdatePackageDraftCommand(
    Guid Id,
    PackageDraftInput Input) : ICommand<ContextPackageDraft>;
