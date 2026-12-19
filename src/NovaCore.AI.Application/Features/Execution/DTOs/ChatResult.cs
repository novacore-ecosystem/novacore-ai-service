namespace NovaCore.AI.Application.Features.Execution.DTOs;

public sealed record ChatResult(
    string Content,
    int InputTokens,
    int OutputTokens,
    ResolvedModel Model,
    ContextUsage? Context);

public sealed record ContextUsage(
    int Tokens,
    bool Truncated,
    bool FromCache,
    int Files);
