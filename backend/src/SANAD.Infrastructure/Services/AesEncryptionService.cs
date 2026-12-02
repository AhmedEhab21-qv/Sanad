using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SANAD.Application.Common;
using SANAD.Infrastructure.Configuration;

namespace SANAD.Infrastructure.Services;

/// <summary>
/// Implements transparent AES-256-CBC encryption for beneficiary PII data at rest
/// and HMAC-SHA256 for deterministic, queryable National ID indexing.
/// </summary>
public sealed class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _key;
    private readonly byte[] _hashKey;

    public AesEncryptionService(IOptions<EncryptionOptions> options)
    {
        var opt = options.Value;
        if (!string.IsNullOrWhiteSpace(opt.Key))
        {
            _key = Convert.FromBase64String(opt.Key);
        }
        else
        {
            // Deterministic 32-byte (256-bit) default development key
            _key = SHA256.HashData(Encoding.UTF8.GetBytes("SANAD_DEFAULT_DEV_ENCRYPTION_KEY_2026"));
        }

        _hashKey = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(opt.HashKey)
            ? "SANAD_NATIONAL_ID_HMAC_PEPPER_KEY_2026_DEFAULT"
            : opt.HashKey);
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            return plainText;
        }

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        var combined = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, combined, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, combined, aes.IV.Length, cipherBytes.Length);

        return Convert.ToBase64String(combined);
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
        {
            return cipherText;
        }

        try
        {
            var combined = Convert.FromBase64String(cipherText);
            if (combined.Length < 17)
            {
                return cipherText;
            }

            using var aes = Aes.Create();
            aes.Key = _key;

            var iv = new byte[16];
            var cipherBytes = new byte[combined.Length - 16];

            Buffer.BlockCopy(combined, 0, iv, 0, 16);
            Buffer.BlockCopy(combined, 16, cipherBytes, 0, cipherBytes.Length);

            using var decryptor = aes.CreateDecryptor(aes.Key, iv);
            var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }
        catch
        {
            return cipherText;
        }
    }

    public string HashNationalId(string nationalId)
    {
        var normalized = nationalId.Trim();
        using var hmac = new HMACSHA256(_hashKey);
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexStringLower(hashBytes);
    }
}
