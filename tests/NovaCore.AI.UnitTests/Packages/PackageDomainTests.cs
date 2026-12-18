using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.UnitTests.Packages;

public sealed class PackageDomainTests
{
    [Theory]
    [InlineData("1.0.0")]
    [InlineData(" 10.20.30 ")]
    public void Version_ParsesValidText(string text)
    {
        PackageVersionNumber.TryParse(text, out _).ShouldBeTrue();
    }

    [Theory]
    [InlineData("1.0")]
    [InlineData("1.0.0.0")]
    [InlineData("a.b.c")]
    [InlineData("1.-1.0")]
    [InlineData("")]
    [InlineData(null)]
    public void Version_RejectsMalformedText(string? text)
    {
        PackageVersionNumber.TryParse(text, out _).ShouldBeFalse();
    }

    [Fact]
    public void Version_ComparesNumericallyNotAsText()
    {
        var nine = PackageVersionNumber.Parse("1.9.0");
        var ten = PackageVersionNumber.Parse("1.10.0");

        ten.CompareTo(nine).ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Draft_NormalizesMetadata_AndDropsDuplicateFiles()
    {
        var file = Guid.NewGuid();

        var draft = ContextPackageDraft.Create(
            " Pack ",
            null,
            "Support",
            ["B", "a"],
            null,
            "Acme",
            [file, file]);

        draft.Name.ShouldBe("Pack");
        draft.Category.ShouldBe("support");
        draft.FileIds.ShouldBe([file]);
    }

    [Fact]
    public void Draft_NeedsFiles_AndAnHttpsCover()
    {
        Should.Throw<Exception>(() => ContextPackageDraft.Create("P", null, null, null, null, "A", []));
        Should.Throw<Exception>(() => ContextPackageDraft.Create("P", null, null, null, "http://x.test/a.png", "A", [Guid.NewGuid()]));
    }

    [Fact]
    public void Draft_KeepsItsReservedPackageId()
    {
        var draft = ContextPackageDraft.Create("P", null, null, null, null, "A", [Guid.NewGuid()]);
        var first = Guid.NewGuid();

        draft.ReservePackageId(first);
        draft.ReservePackageId(Guid.NewGuid());

        draft.PackageId.ShouldBe(first);
    }
}
