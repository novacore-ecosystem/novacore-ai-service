namespace NovaCore.AI.Application.Abstractions.Models;

public interface ISecretProtector
{
    /// <summary>
    /// Encrypts a secret for storage
    /// </summary>
    /// <param name="secret">Plain secret</param>
    /// <returns>Cipher text</returns>
    string Protect(string secret);

    /// <summary>
    /// Decrypts a stored secret
    /// </summary>
    /// <param name="cipher">Cipher text</param>
    /// <returns>Plain secret</returns>
    string Unprotect(string cipher);
}
