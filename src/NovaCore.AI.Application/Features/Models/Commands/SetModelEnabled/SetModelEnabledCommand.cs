namespace NovaCore.AI.Application.Features.Models.Commands.SetModelEnabled;

public sealed record SetModelEnabledCommand(string Id, bool Enabled) : ICommand;
