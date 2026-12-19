using System.Security.Cryptography;
using System.Text;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.BuildingBlock.Caching;

namespace NovaCore.AI.Application.Common.Composition;

/// <summary>
/// Turns the files an application feature selected into one text for the model
/// </summary>
/// <remarks>
/// The cache key holds tenant, feature, configuration version, budget and the current version of every selected file, so any change produces a new key; the previous key of the same feature is removed.
/// </remarks>
public sealed class ContextComposer(
    IContextConfigStore configStore,
    IContextStore contextStore,
    IObjectStorage storage,
    ICacheService cache,
    ITenantContext tenantContext,
    ITokenEstimator estimator,
    IContextTrimStrategy trimStrategy,
    ContextSettings settings) : IContextComposer
{
    public async Task<ComposedContext?> ComposeAsync(
        string application,
        string feature,
        int? maxTokens = null,
        CancellationToken ct = default)
    {
        var app = application.Trim().ToLowerInvariant();
        var feat = feature.Trim().ToLowerInvariant();
        var assignment = await configStore.FindAssignmentAsync(app, feat, ct)
            ?? await configStore.FindAssignmentAsync(app, ContextAssignment.AnyFeature, ct);
        if (assignment is null || !assignment.IsActive) return null;

        var configuration = await configStore.FindConfigurationAsync(assignment.ConfigurationId, ct)
            ?? throw new NotFoundException(nameof(ContextConfiguration), assignment.ConfigurationId);
        var budget = maxTokens ?? assignment.MaxTokens ?? settings.DefaultTokenBudget;

        var files = await SelectAsync(configuration, ct);
        var key = BuildKey(
            app,
            feat,
            configuration,
            budget,
            files);
        var lastKey = LastKeyName(app, feat);

        var cached = await cache.GetAsync<ComposedContext>(key, ct);
        if (cached is not null) return cached with { FromCache = true };

        var composed = await BuildAsync(
            files,
            budget,
            key,
            ct);
        await cache.SetAsync(
            key,
            composed,
            settings.CompositionCacheTtl,
            ct);
        await ReplaceLastKeyAsync(
            lastKey,
            key,
            ct);

        return composed;
    }

    private async Task<List<SelectedFile>> SelectAsync(
        ContextConfiguration configuration,
        CancellationToken ct)
    {
        var seen = new HashSet<Guid>();
        var ordered = new List<SelectedFile>();
        foreach (var selector in configuration.Selectors)
        {
            var found = await contextStore.SelectFilesAsync(selector, ct);
            foreach (var item in found.Where(x => seen.Add(x.File.Id)))
                ordered.Add(item);
        }

        return ordered;
    }

    private async Task<ComposedContext> BuildAsync(
        List<SelectedFile> files,
        int budget,
        string key,
        CancellationToken ct)
    {
        var texts = new Dictionary<Guid, string>();
        var segments = new List<ContextSegment>();
        var candidates = new List<TrimCandidate>();
        foreach (var item in files)
        {
            var text = await ReadTextAsync(item, ct);
            if (text is null)
            {
                segments.Add(Segment(item, 0, false, "not readable as text"));
                continue;
            }

            texts[item.File.Id] = text;
            candidates.Add(new TrimCandidate(item.File.Id, estimator.Estimate(text)));
        }

        var decisions = trimStrategy.Decide(candidates, budget).ToDictionary(x => x.FileId);
        var body = new StringBuilder();
        var total = 0;
        foreach (var item in files.Where(x => texts.ContainsKey(x.File.Id)))
        {
            var decision = decisions[item.File.Id];
            var tokens = candidates.First(x => x.FileId == item.File.Id).Tokens;
            segments.Add(Segment(item, tokens, decision.Included, decision.Reason));
            if (!decision.Included) continue;

            body.Append("### ").Append(item.Path).Append('\n');
            body.Append(texts[item.File.Id].Trim()).Append('\n');
            body.Append('\n');
            total += tokens;
        }

        var orderedSegments = files
            .Select(x => segments.First(s => s.FileId == x.File.Id))
            .ToList();

        return new ComposedContext(
            body.ToString().TrimEnd(),
            total,
            budget,
            orderedSegments.Any(x => !x.Included),
            orderedSegments,
            key,
            false);
    }

    private async Task<string?> ReadTextAsync(
        SelectedFile item,
        CancellationToken ct)
    {
        var isText = settings.IsText(item.File.ContentType);
        var isTooBig = item.File.SizeBytes > settings.MaxComposeFileBytes;
        if (!isText || isTooBig) return null;

        await using var stream = await storage.OpenReadAsync(item.StorageKey, ct);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        return await reader.ReadToEndAsync(ct);
    }

    private string BuildKey(
        string application,
        string feature,
        ContextConfiguration configuration,
        int budget,
        List<SelectedFile> files)
    {
        var tenant = tenantContext.TenantId?.ToString("N") ?? "host";
        var content = string.Join(
            ';',
            files.Select(x => $"{x.File.Id:N}:{x.File.CurrentVersion}"));
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)))[..16];

        return $"ai:ctx:{tenant}:{application}:{feature}:{configuration.Id:N}:v{configuration.Version}:b{budget}:{hash}";
    }

    private string LastKeyName(
        string application,
        string feature)
        => $"ai:ctx-last:{tenantContext.TenantId?.ToString("N") ?? "host"}:{application}:{feature}";

    private async Task ReplaceLastKeyAsync(
        string lastKeyName,
        string newKey,
        CancellationToken ct)
    {
        var previous = await cache.GetAsync<string>(lastKeyName, ct);
        if (previous is not null && previous != newKey)
            await cache.RemoveAsync(previous, ct);

        await cache.SetAsync(
            lastKeyName,
            newKey,
            settings.CompositionCacheTtl,
            ct);
    }

    private static ContextSegment Segment(
        SelectedFile item,
        int tokens,
        bool included,
        string? reason)
        => new(
            item.File.Id,
            item.File.Name,
            item.Path,
            item.File.CurrentVersion,
            tokens,
            included,
            reason);
}
