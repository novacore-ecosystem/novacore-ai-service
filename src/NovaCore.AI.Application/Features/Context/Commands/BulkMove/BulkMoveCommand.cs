using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Commands.BulkMove;

public sealed record BulkMoveCommand(
    IReadOnlyCollection<BulkItem> Items,
    Guid? TargetFolderId) : ICommand<BulkItemResult[]>;
