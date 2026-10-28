using System;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Password security. Passwords are NEVER stored - only a salted PBKDF2 hash (SHA-256, 100,000 rounds).
/// Stored format:  PBKDF2$rounds$salt$hash
/// </summary>
public static class PasswordHasher
{
    private const int Rounds = 100000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string Hash(string password)
    {
        byte[] salt = new byte[SaltSize];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        byte[] hash = Derive(password, salt, Rounds);
        return "PBKDF2$" + Rounds + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
    }

    public static bool Verify(string password, string stored)
    {
        if (string.IsNullOrEmpty(stored)) return false;
        string[] parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2") return false;

        int rounds;
        if (!int.TryParse(parts[1], out rounds)) return false;

        byte[] salt = Convert.FromBase64String(parts[2]);
        byte[] expected = Convert.FromBase64String(parts[3]);
        byte[] actual = Derive(password, salt, rounds);
        return ConstantTimeEquals(expected, actual);
    }

    private static byte[] Derive(string password, byte[] salt, int rounds)
    {
        using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, rounds, HashAlgorithmName.SHA256))
        {
            return kdf.GetBytes(HashSize);
        }
    }

    /// <summary>Compares two byte arrays in constant time so timing cannot reveal how much matched.</summary>
    public static bool ConstantTimeEquals(byte[] a, byte[] b)
    {
        if (a == null || b == null || a.Length != b.Length) return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }

    public static bool ConstantTimeEquals(string a, string b)
    {
        return ConstantTimeEquals(Encoding.UTF8.GetBytes(a ?? ""), Encoding.UTF8.GetBytes(b ?? ""));
    }

    /// <summary>Random number from 0 to max-1 using a cryptographic generator (no modulo bias).</summary>
    public static int RandomInt(int max)
    {
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            byte[] buf = new byte[4];
            uint limit = uint.MaxValue - (uint.MaxValue % (uint)max);
            uint value;
            do
            {
                rng.GetBytes(buf);
                value = BitConverter.ToUInt32(buf, 0);
            } while (value >= limit);
            return (int)(value % (uint)max);
        }
    }

    /// <summary>Generates a strong random password (used for admin invitations). Always has upper, lower, digit and symbol.</summary>
    public static string RandomPassword(int length)
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string symbols = "!@#$%&*?";
        string all = upper + lower + digits + symbols;

        char[] chars = new char[length];
        chars[0] = upper[RandomInt(upper.Length)];
        chars[1] = lower[RandomInt(lower.Length)];
        chars[2] = digits[RandomInt(digits.Length)];
        chars[3] = symbols[RandomInt(symbols.Length)];
        for (int i = 4; i < length; i++) chars[i] = all[RandomInt(all.Length)];

        // shuffle so the first four characters are not predictable
        for (int i = length - 1; i > 0; i--)
        {
            int j = RandomInt(i + 1);
            char tmp = chars[i]; chars[i] = chars[j]; chars[j] = tmp;
        }
        return new string(chars);
    }
}
