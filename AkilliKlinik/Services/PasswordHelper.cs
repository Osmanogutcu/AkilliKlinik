using System.Security.Cryptography;
using System.Text;

namespace AkilliKlinik.Services;

public static class PasswordHelper
{
    private const string Pbkdf2Prefix = "$PBKDF2$";
    private const string LegacySha256Prefix = "$SHA256$";
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int DefaultIterations = 100_000;

    public static string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Şifre boş olamaz.");
        }

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, DefaultIterations, HashAlgorithmName.SHA256, KeySize);

        return $"{Pbkdf2Prefix}{DefaultIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool IsStrongHash(string? storedPassword)
    {
        return !string.IsNullOrEmpty(storedPassword) && storedPassword.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal);
    }

    public static bool IsHashed(string? storedPassword)
    {
        return !string.IsNullOrEmpty(storedPassword)
            && (storedPassword.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal)
                || storedPassword.StartsWith(LegacySha256Prefix, StringComparison.Ordinal));
    }

    public static bool VerifyPassword(string password, string storedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
        {
            return false;
        }

        if (storedPassword.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
        {
            string[] parts = storedPassword.Split('$', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out int iterations) || iterations < 10_000)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);
                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch
            {
                return false;
            }
        }

        if (storedPassword.StartsWith(LegacySha256Prefix, StringComparison.Ordinal))
        {
            string[] parts = storedPassword.Split('$', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3 || parts[0] != "SHA256")
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expectedHash = Convert.FromBase64String(parts[2]);
                byte[] actualHash = ComputeLegacySha256(password, salt);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch
            {
                return false;
            }
        }

        byte[] inputBytes = Encoding.UTF8.GetBytes(password);
        byte[] storedBytes = Encoding.UTF8.GetBytes(storedPassword);
        return CryptographicOperations.FixedTimeEquals(inputBytes, storedBytes);
    }

    private static byte[] ComputeLegacySha256(string password, byte[] salt)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] combined = new byte[salt.Length + passwordBytes.Length];
        Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
        Buffer.BlockCopy(passwordBytes, 0, combined, salt.Length, passwordBytes.Length);
        return SHA256.HashData(combined);
    }
}
