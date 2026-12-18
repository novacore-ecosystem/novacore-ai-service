using NovaCore.AI.Domain.Marketplace;

namespace NovaCore.AI.UnitTests.Packages;

public sealed class AccessRequestTests
{
    private static MarketplacePackage Package(PackageStatus status = PackageStatus.Active)
        => new()
        {
            Id = Guid.NewGuid(),
            PublisherTenantId = "publisher",
            Status = status,
        };

    private static AccessRequest Pending()
        => AccessRequest.Create(
            Package(),
            "requester",
            "Requester",
            null);

    [Fact]
    public void Create_RejectsOwnAndWithdrawnPackages()
    {
        Should.Throw<Exception>(() => AccessRequest.Create(Package(), "publisher", "Me", null));
        Should.Throw<Exception>(() => AccessRequest.Create(Package(PackageStatus.Withdrawn), "requester", "R", null));
    }

    [Fact]
    public void Approve_WorksOnceAndOnlyForThePublisher()
    {
        var request = Pending();

        Should.Throw<Exception>(() => request.Approve("requester", null, null));
        request.Approve("publisher", Guid.NewGuid(), "ok");

        request.Status.ShouldBe(AccessRequestStatus.Approved);
        request.DecidedAt.ShouldNotBeNull();
        Should.Throw<Exception>(() => request.Reject("publisher", null, null));
    }

    [Fact]
    public void Cancel_WorksOnlyForTheRequester_WhilePending()
    {
        var request = Pending();

        Should.Throw<Exception>(() => request.Cancel("publisher", null));
        request.Cancel("requester", null);

        request.Status.ShouldBe(AccessRequestStatus.Cancelled);
        Should.Throw<Exception>(() => request.Approve("publisher", null, null));
    }
}
