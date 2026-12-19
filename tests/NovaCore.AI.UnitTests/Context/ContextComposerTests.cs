using System.Text;

using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Abstractions.Context;
using NovaCore.AI.Application.Abstractions.Tenancy;
using NovaCore.AI.Application.Common.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Domain.Composition;
using NovaCore.AI.Domain.Context;
using NovaCore.AI.UnitTests.Support;

namespace NovaCore.AI.UnitTests.Context;

public sealed class ContextComposerTests
{
    private sealed class MemoryStorage : IObjectStorage
    {
        public Dictionary<string, string> Objects { get; } = [];
        public int Reads { get; private set; }

        public Task<Stream> OpenReadAsync(string key, CancellationToken ct = default)
        {
            Reads++;
            return Task.FromResult<Stream>(new MemoryStream(Encoding.UTF8.GetBytes(Objects[key])));
        }

        public Task<StoredObjectInfo?> HeadAsync(string key, CancellationToken ct = default) => throw new NotSupportedException();
        public Task PutAsync(string key, Stream content, string contentType, CancellationToken ct = default) => throw new NotSupportedException();
        public Task CopyAsync(string sourceKey, string targetKey, CancellationToken ct = default) => throw new NotSupportedException();
        public Task DeleteAsync(string key, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<SignedUrl> CreateUploadUrlAsync(string key, string contentType, TimeSpan lifetime, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<SignedUrl> CreateDownloadUrlAsync(string key, string fileName, TimeSpan lifetime, CancellationToken ct = default) => throw new NotSupportedException();
    }

    private readonly MemoryStorage _storage = new();
    private readonly DictionaryCache _cache = new();
    private readonly IContextConfigStore _configs = Substitute.For<IContextConfigStore>();
    private readonly IContextStore _files = Substitute.For<IContextStore>();
    private readonly ContextConfiguration _configuration;
    private readonly ContextComposer _composer;

    public ContextComposerTests()
    {
        var tenant = Substitute.For<ITenantContext>();
        tenant.TenantId.Returns(Guid.NewGuid());
        _configuration = ContextConfiguration.Create(
            "care",
            null,
            [new ContextSelector { Kind = SelectorKind.Tag, Key = "care" }]);
        _configs.FindAssignmentAsync("care-app", "chat", Arg.Any<CancellationToken>())
            .Returns(ContextAssignment.Create("care-app", "chat", _configuration.Id, null));
        _configs.FindConfigurationAsync(_configuration.Id, Arg.Any<CancellationToken>())
            .Returns(_configuration);
        _composer = new ContextComposer(
            _configs,
            _files,
            _storage,
            _cache,
            tenant,
            new CharacterTokenEstimator(),
            new WholeFileTrimStrategy(),
            new ContextSettings());
    }

    private SelectedFile AddFile(
        string path,
        string text,
        string contentType = "text/markdown",
        int version = 1)
    {
        var name = path.Split('/').Last();
        var file = ContextFile.CreatePending(null, name, contentType);
        file.Activate(version, Encoding.UTF8.GetByteCount(text), contentType);
        var key = $"k/{file.Id:N}/{version}";
        _storage.Objects[key] = text;

        return new SelectedFile(file, path, key);
    }

    private void Select(params SelectedFile[] files)
        => _files.SelectFilesAsync(Arg.Any<ContextSelector>(), Arg.Any<CancellationToken>())
            .Returns(files);

    [Fact]
    public async Task Unassigned_ReturnsNull()
    {
        var result = await _composer.ComposeAsync("other-app", "chat");

        result.ShouldBeNull();
    }

    [Fact]
    public async Task Files_AreJoinedInSelectionOrderWithTheirPaths()
    {
        Select(AddFile("Policies/b.md", "Second"), AddFile("Policies/a.md", "First"));

        var result = await _composer.ComposeAsync("care-app", "chat");

        result!.Text.ShouldBe("### Policies/b.md\nSecond\n\n### Policies/a.md\nFirst");
        result.Segments.Select(x => x.Name).ShouldBe(["b.md", "a.md"]);
    }

    [Fact]
    public async Task SameFileInTwoRules_IsIncludedOnce()
    {
        var shared = AddFile("a.md", "Only once");
        _configuration.Replace(
            "care",
            null,
            [
                new ContextSelector { Kind = SelectorKind.Tag, Key = "x" },
                new ContextSelector { Kind = SelectorKind.Category, Key = "y" },
            ]);
        Select(shared);

        var result = await _composer.ComposeAsync("care-app", "chat");

        result!.Segments.Count.ShouldBe(1);
    }

    [Fact]
    public async Task OverBudgetFile_IsLeftOutWholeAndReported()
    {
        var big = AddFile("big.md", new string('x', 4000));
        var small = AddFile("small.md", "tiny");
        Select(big, small);

        var result = await _composer.ComposeAsync("care-app", "chat", maxTokens: 100);

        result!.Truncated.ShouldBeTrue();
        result.Segments.Single(x => x.Name == "big.md").Included.ShouldBeFalse();
        result.Segments.Single(x => x.Name == "big.md").Reason.ShouldBe("over budget");
        result.Text.ShouldContain("tiny");
        result.Text.ShouldNotContain("xxxx");
        result.TotalTokens.ShouldBeLessThanOrEqualTo(100);
    }

    [Fact]
    public async Task NonTextFile_IsSkippedWithAReason()
    {
        Select(AddFile("doc.pdf", "%PDF", "application/pdf"), AddFile("a.md", "text"));

        var result = await _composer.ComposeAsync("care-app", "chat");

        result!.Segments.Single(x => x.Name == "doc.pdf").Included.ShouldBeFalse();
        result.Text.ShouldNotContain("PDF");
    }

    [Fact]
    public async Task SecondCall_IsServedFromCacheWithoutReadingStorage()
    {
        Select(AddFile("a.md", "text"));

        var first = await _composer.ComposeAsync("care-app", "chat");
        var readsAfterFirst = _storage.Reads;
        var second = await _composer.ComposeAsync("care-app", "chat");

        first!.FromCache.ShouldBeFalse();
        second!.FromCache.ShouldBeTrue();
        _storage.Reads.ShouldBe(readsAfterFirst);
        second.Text.ShouldBe(first.Text);
    }

    [Fact]
    public async Task ChangedFileVersion_MissesTheCacheAndDropsTheOldEntry()
    {
        var file = AddFile("a.md", "old text");
        Select(file);
        var first = await _composer.ComposeAsync("care-app", "chat");

        var updated = AddFile("a.md", "new text", version: 2);
        Select(updated);
        var second = await _composer.ComposeAsync("care-app", "chat");

        second!.FromCache.ShouldBeFalse();
        second.CacheKey.ShouldNotBe(first!.CacheKey);
        second.Text.ShouldContain("new text");
        (await _cache.ExistsAsync(first.CacheKey)).ShouldBeFalse();
    }

    [Fact]
    public async Task ChangedConfigurationVersion_ChangesTheKey()
    {
        Select(AddFile("a.md", "text"));
        var first = await _composer.ComposeAsync("care-app", "chat");

        _configuration.Replace("care", "edited", _configuration.Selectors);
        var second = await _composer.ComposeAsync("care-app", "chat");

        second!.CacheKey.ShouldNotBe(first!.CacheKey);
    }

    [Fact]
    public async Task DifferentBudget_DoesNotShareACacheEntry()
    {
        Select(AddFile("a.md", "text"));

        var a = await _composer.ComposeAsync("care-app", "chat", 50);
        var b = await _composer.ComposeAsync("care-app", "chat", 60);

        a!.CacheKey.ShouldNotBe(b!.CacheKey);
    }
}
