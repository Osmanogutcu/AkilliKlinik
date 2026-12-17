using System.Security.Cryptography;
using System.Text;

namespace AkilliKlinik.Services;

public static class PasswordHelper
{
    private const string Prefix = "$SHA256$";
    private const int SaltSize = 16;

    public static string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Şifre boş olamaz.");
        }

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = ComputeSha256(password, salt);

        return $"{Prefix}{Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool IsHashed(string? storedPassword)
    {
        return !string.IsNullOrEmpty(storedPassword) && storedPassword.StartsWith(Prefix, StringComparison.Ordinal);
    }

    public static bool VerifyPassword(string password, string storedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
        {
            return false;
        }

        if (!IsHashed(storedPassword))
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            byte[] storedBytes = Encoding.UTF8.GetBytes(storedPassword);
            return CryptographicOperations.FixedTimeEquals(inputBytes, storedBytes);
        }

        string[] parts = storedPassword.Split('$', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3 || parts[0] != "SHA256")
        {
            return false;
        }

        try
        {
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expectedHash = Convert.FromBase64String(parts[2]);
            byte[] actualHash = ComputeSha256(password, salt);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

    private static byte[] ComputeSha256(string password, byte[] salt)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] combined = new byte[salt.Length + passwordBytes.Length];
        Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
        Buffer.BlockCopy(passwordBytes, 0, combined, salt.Length, passwordBytes.Length);
        return SHA256.HashData(combined);
    }
}

