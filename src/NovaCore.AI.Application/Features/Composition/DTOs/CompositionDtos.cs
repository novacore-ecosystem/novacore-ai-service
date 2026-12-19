namespace NovaCore.AI.Application.Features.Composition.DTOs;

public sealed record SelectorDto(
    SelectorKind Kind,
    Guid? TargetId,
    string? Key,
    bool IncludeSubfolders)
{
    public static SelectorDto From(ContextSelector x)
        => new(
            x.Kind,
            x.TargetId,
            x.Key,
            x.IncludeSubfolders);

    public ContextSelector ToSelector()
        => new()
        {
            Kind = Kind,
            TargetId = TargetId,
            Key = Key,
            IncludeSubfolders = IncludeSubfolders,
        };
}

public sealed record ConfigurationDto(
    Guid Id,
    string Name,
    string Description,
    int Version,
    List<SelectorDto> Selectors)
{
    public static ConfigurationDto From(ContextConfiguration x)
        => new(
            x.Id,
            x.Name,
            x.Description,
            x.Version,
            [.. x.Selectors.Select(SelectorDto.From)]);
}

public sealed record AssignmentDto(
    Guid Id,
    string Application,
    string Feature,
    Guid ConfigurationId,
    int? MaxTokens,
    bool IsActive)
{
    public static AssignmentDto From(ContextAssignment x)
        => new(
            x.Id,
            x.Application,
            x.Feature,
            x.ConfigurationId,
            x.MaxTokens,
            x.IsActive);
}
