using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.BulkDelete;

public sealed record BulkDeleteCommand(
    IReadOnlyCollection<BulkItem> Items) : ICommand<BulkItemResult[]>;
