namespace SANAD.Application.Common;

/// <summary>
/// Service abstraction for encrypting, decrypting, and hashing sensitive beneficiary data.
/// Kept in Application layer to allow business services to transparently protect PII before persistence.
/// </summary>
public interface IEncryptionService
{
    string Encrypt(string plainText);

    string Decrypt(string cipherText);

    string HashNationalId(string nationalId);
}
