using NovaCore.AI.Domain.Composition;

namespace NovaCore.AI.UnitTests.Context;

public sealed class ContextConfigDomainTests
{
    [Fact]
    public void Selector_NeedsWhatItsKindRequires()
    {
        Should.Throw<DomainException>(() => new ContextSelector { Kind = SelectorKind.Folder }.Validate());
        Should.Throw<DomainException>(() => new ContextSelector { Kind = SelectorKind.Tag, Key = " " }.Validate());
    }

    [Fact]
    public void Configuration_EveryChangeBumpsTheVersion()
    {
        var configuration = ContextConfiguration.Create("a", null, []);

        configuration.Replace("a", "x", []);

        configuration.Version.ShouldBe(2);
    }

    [Fact]
    public void Configuration_LimitsTheNumberOfRules()
    {
        var rules = Enumerable.Range(0, 51).Select(_ => new ContextSelector { Kind = SelectorKind.Tag, Key = "t" });

        Should.Throw<DomainException>(() => ContextConfiguration.Create("a", null, rules));
    }

    [Fact]
    public void Assignment_RejectsNonPositiveBudget()
    {
        Should.Throw<DomainException>(() => ContextAssignment.Create("app", "feat", Guid.NewGuid(), 0));
    }
}
