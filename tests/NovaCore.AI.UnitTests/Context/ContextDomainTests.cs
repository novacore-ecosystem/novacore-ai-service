using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Domain.Context;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.UnitTests.Context;

public sealed class ContextDomainTests
{
    [Theory]
    [InlineData("../etc")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    [InlineData("..")]
    [InlineData(".")]
    [InlineData("")]
    [InlineData("tab\there")]
    public void Names_RejectPathLikeText(string name)
    {
        Should.Throw<DomainException>(() => ContextFolder.Create(null, name));
    }

    [Fact]
    public void Folder_BuildsPathFromParent()
    {
        var root = ContextFolder.Create(null, "Policies");
        var child = ContextFolder.Create(root, "Care");

        child.Path.ShouldBe("/Policies/Care");
        child.ParentId.ShouldBe(root.Id);
    }

    [Fact]
    public void Folder_CannotMoveIntoItsOwnBranch()
    {
        var root = ContextFolder.Create(null, "A");
        var child = ContextFolder.Create(root, "B");
        var grandchild = ContextFolder.Create(child, "C");

        Should.Throw<DomainException>(() => root.MoveTo(grandchild));
        Should.Throw<DomainException>(() => root.MoveTo(root));
    }

    [Fact]
    public void Folder_RebaseRewritesDescendantPaths()
    {
        var root = ContextFolder.Create(null, "A");
        var child = ContextFolder.Create(root, "B");
        var oldPath = root.Path;

        root.Rename("Z", null);
        child.Rebase(oldPath, root.Path);

        child.Path.ShouldBe("/Z/B");
    }

    [Fact]
    public void SiblingPrefix_IsNotADescendant()
    {
        var root = ContextFolder.Create(null, "A");
        var sibling = ContextFolder.Create(null, "AB");

        Should.NotThrow(() => root.MoveTo(sibling));
    }

    [Fact]
    public void Tags_AreLoweredDistinctAndLimited()
    {
        var tags = ContextNames.NormalizeTags([" Care ", "care", "Sales", ""]);

        tags.ShouldBe(["care", "sales"]);
        Should.Throw<DomainException>(() => ContextNames.NormalizeTags(Enumerable.Range(0, 21).Select(i => $"t{i}")));
    }

    [Fact]
    public void Version_CommitTwiceKeepsTheFirstResult()
    {
        var version = ContextFileVersion.CreatePending(
            Guid.NewGuid(), 1, "k", "text/plain", 10, null, DateTime.UtcNow.AddHours(1), null);

        version.Commit(10);
        version.Commit(99);

        version.SizeBytes.ShouldBe(10);
        version.Status.ShouldBe(VersionStatus.Committed);
    }

    [Fact]
    public void Version_FailedUploadCannotBeCommitted()
    {
        var version = ContextFileVersion.CreatePending(
            Guid.NewGuid(), 1, "k", "text/plain", 10, null, DateTime.UtcNow.AddHours(1), null);
        version.Fail();

        Should.Throw<DomainException>(() => version.Commit(10));
    }

    [Fact]
    public void File_OlderVersionDoesNotReplaceTheCurrentOne()
    {
        var file = ContextFile.CreatePending(null, "a.txt", "text/plain");
        file.Activate(2, 20, "text/plain");

        file.Activate(1, 10, "text/markdown");

        file.CurrentVersion.ShouldBe(2);
        file.SizeBytes.ShouldBe(20);
    }

    [Fact]
    public void StorageKeys_StayInsideTheTenantNamespace()
    {
        var tenantA = Guid.NewGuid().ToString("N");
        var tenantB = Guid.NewGuid().ToString("N");
        var key = ContextStorageKeys.ForVersion(tenantA, Guid.NewGuid(), 1);

        ContextStorageKeys.Belongs(tenantA, key).ShouldBeTrue();
        ContextStorageKeys.Belongs(tenantB, key).ShouldBeFalse();
        ContextStorageKeys.Belongs(tenantA, key + "/../../other").ShouldBeFalse();
    }

    [Theory]
    [InlineData("text/plain", true)]
    [InlineData("text/markdown; charset=utf-8", true)]
    [InlineData("application/json", true)]
    [InlineData("application/x-msdownload", false)]
    [InlineData("image/png", false)]
    public void Settings_AllowOnlyListedContentTypes(string type, bool expected)
    {
        new ContextSettings().Allows(type).ShouldBe(expected);
    }
}
