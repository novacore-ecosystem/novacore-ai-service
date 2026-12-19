namespace NovaCore.AI.Application.Features.Models.Commands.SetCredential;

public sealed record SetCredentialCommand(
    string Provider,
    string Secret,
    string? BaseUrl) : ICommand<ProviderCredential>;
