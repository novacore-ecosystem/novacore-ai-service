namespace NovaCore.AI.Application.Features.Packages.Commands.PublishPackage;

public sealed record PublishPackageCommand(
    Guid DraftId,
    string Version,
    string? Notes) : ICommand<PackageVersionDocument>;
