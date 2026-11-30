namespace SANAD.Infrastructure.Configuration;

public sealed class EncryptionOptions
{
    public const string SectionName = "Encryption";

    /// <summary>
    /// Base64-encoded 256-bit (32 bytes) AES encryption key.
    /// If left empty in development, a deterministic fallback development key is used.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Key/pepper used for HMAC-SHA256 hashing of Egyptian National IDs.
    /// </summary>
    public string HashKey { get; set; } = "SANAD_NATIONAL_ID_HMAC_PEPPER_KEY_2026_DEFAULT";
}
