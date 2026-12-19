namespace NovaCore.AI.Application.Features.Packages.Commands.CreatePackageDraft;

public sealed record CreatePackageDraftCommand(
    PackageDraftInput Input) : ICommand<ContextPackageDraft>;
