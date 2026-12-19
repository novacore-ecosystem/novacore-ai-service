namespace NovaCore.AI.Application.Features.Packages.Commands.SetPackageStatus;

public sealed record SetPackageStatusCommand(
    Guid PackageId,
    PackageStatus Status) : ICommand;
