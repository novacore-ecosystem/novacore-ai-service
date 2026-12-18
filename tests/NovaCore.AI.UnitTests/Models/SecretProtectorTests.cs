using NovaCore.AI.Infrastructure.Models;
using NovaCore.AI.Infrastructure.Models.Configuration;

namespace NovaCore.AI.UnitTests.Models;

public sealed class SecretProtectorTests
{
    private static SecretProtector Create()
        => new(Microsoft.Extensions.Options.Options.Create(new CredentialEncryptionOptions
        {
            EncryptionKey = Convert.ToBase64String(new byte[32].Select((_, i) => (byte)(i + 1)).ToArray()),
        }));

    [Fact]
    public void Protect_RoundTripsAndHidesThePlainText()
    {
        var protector = Create();

        var cipher = protector.Protect("sk-secret-value");

        cipher.ShouldNotContain("secret");
        protector.Unprotect(cipher).ShouldBe("sk-secret-value");
    }

    [Fact]
    public void Protect_UsesAFreshNonceEveryTime()
    {
        var protector = Create();

        protector.Protect("same").ShouldNotBe(protector.Protect("same"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-base64!!")]
    [InlineData("AAAA")]
    public void Options_RejectKeysThatAreNot256Bit(string key)
    {
        CredentialEncryptionOptions
            .IsValid(new CredentialEncryptionOptions { EncryptionKey = key })
            .ShouldBeFalse();
    }
}
