using NovaCore.AI.Infrastructure.Models.Configuration;
using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;

namespace NovaCore.AI.Infrastructure.Models;

public sealed class SecretProtector(IOptions<CredentialEncryptionOptions> options) : ISecretProtector
{
    private readonly byte[] _key = SecretCipher.ParseKey(options.Value.EncryptionKey);

    public string Protect(string secret)
        => SecretCipher.Encrypt(secret, _key);

    public string Unprotect(string cipher)
        => SecretCipher.Decrypt(cipher, _key);
}
