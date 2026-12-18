using NovaCore.AI.API.Security;

namespace NovaCore.AI.UnitTests.Api;

public sealed class JwtSettingsTests
{
    [Fact]
    public void IsComplete_RequiresLongKeyIssuerAndAudience()
    {
        var complete = new JwtSettings
        {
            SecretKey = new string('k', 32),
            Issuer = "issuer",
            Audience = "audience",
        };

        JwtSettings.IsComplete(complete).ShouldBeTrue();
    }

    [Theory]
    [InlineData(31, "issuer", "audience")]
    [InlineData(32, "", "audience")]
    [InlineData(32, "issuer", " ")]
    public void IsComplete_RejectsAnyMissingPart(
        int keyLength,
        string issuer,
        string audience)
    {
        var settings = new JwtSettings
        {
            SecretKey = new string('k', keyLength),
            Issuer = issuer,
            Audience = audience,
        };

        JwtSettings.IsComplete(settings).ShouldBeFalse();
    }
}
