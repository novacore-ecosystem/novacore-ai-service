namespace NovaCore.AI.Application.Features.Models.Commands.RemoveCredential;

public sealed record RemoveCredentialCommand(string Provider) : ICommand;
