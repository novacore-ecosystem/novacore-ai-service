namespace NovaCore.AI.Application.Features.Packages.Commands.ImportPackage;

public sealed record ImportPackageCommand(
    Guid PackageId,
    string Version) : ICommand<ContextPackageImport>;
