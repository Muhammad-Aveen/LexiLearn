using System;
using System.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;

public enum OtpResult { Ok, Invalid, Expired, TooManyAttempts, NotFound }

/// <summary>
/// One-time passcodes (OTP) sent by email.
/// Rules: 6 digits, valid 2 minutes, max 5 wrong tries, new code only every 60 seconds.
/// The code itself is never stored - only a keyed hash (HMAC-SHA256).
/// </summary>
public static class OtpService
{
    public const int ExpiryMinutes = 2;
    public const int MaxAttempts = 5;
    public const int ResendSeconds = 60;

    /// <summary>How many seconds until a new code may be requested (0 = allowed now).</summary>
    public static int SecondsUntilResend(string email, string purpose)
    {
        object last = Db.Scalar(
            "SELECT TOP 1 CreatedAt FROM EmailOtps WHERE Email = @e AND Purpose = @p ORDER BY CreatedAt DESC, OtpID DESC",
            Db.P("@e", UserRepository.NormalizeEmail(email)), Db.P("@p", purpose));
        if (last == null) return 0;

        int elapsed = (int)(DateTime.Now - (DateTime)last).TotalSeconds;
        int left = ResendSeconds - elapsed;
        return left > 0 ? left : 0;
    }

    /// <summary>INSERT: creates a fresh code (older codes stop working) and returns the plain code so it can be emailed.</summary>
    public static string Create(string email, string purpose)
    {
        email = UserRepository.NormalizeEmail(email);
        string code = GenerateCode();

        Db.Execute("UPDATE EmailOtps SET IsUsed = 1 WHERE Email = @e AND Purpose = @p AND IsUsed = 0",
            Db.P("@e", email), Db.P("@p", purpose));

        Db.Execute("INSERT INTO EmailOtps (Email, Purpose, CodeHash, ExpiresAt, CreatedAt) VALUES (@e, @p, @h, @x, @c)",
            Db.P("@e", email), Db.P("@p", purpose), Db.P("@h", HashCode(email, purpose, code)),
            Db.P("@x", DateTime.Now.AddMinutes(ExpiryMinutes)), Db.P("@c", DateTime.Now));

        return code;
    }

    /// <summary>Checks the code the user typed.</summary>
    public static OtpResult Verify(string email, string purpose, string code)
    {
        email = UserRepository.NormalizeEmail(email);
        code = (code ?? "").Trim();

        DataTable t = Db.Query(
            "SELECT TOP 1 OtpID, CodeHash, ExpiresAt, Attempts FROM EmailOtps " +
            "WHERE Email = @e AND Purpose = @p AND IsUsed = 0 ORDER BY CreatedAt DESC, OtpID DESC",
            Db.P("@e", email), Db.P("@p", purpose));

        if (t.Rows.Count == 0) return OtpResult.NotFound;

        DataRow row = t.Rows[0];
        int id = (int)row["OtpID"];
        int attempts = (int)row["Attempts"];

        if ((DateTime)row["ExpiresAt"] < DateTime.Now) return OtpResult.Expired;
        if (attempts >= MaxAttempts) return OtpResult.TooManyAttempts;

        string expected = (string)row["CodeHash"];
        if (PasswordHasher.ConstantTimeEquals(expected, HashCode(email, purpose, code)))
        {
            Db.Execute("UPDATE EmailOtps SET IsUsed = 1 WHERE OtpID = @id", Db.P("@id", id));
            return OtpResult.Ok;
        }

        Db.Execute("UPDATE EmailOtps SET Attempts = Attempts + 1 WHERE OtpID = @id", Db.P("@id", id));
        return (attempts + 1 >= MaxAttempts) ? OtpResult.TooManyAttempts : OtpResult.Invalid;
    }

    private static string GenerateCode()
    {
        return PasswordHasher.RandomInt(1000000).ToString("D6");
    }

    private static string HashCode(string email, string purpose, string code)
    {
        string secret = ConfigurationManager.AppSettings["OtpSecret"] ?? "lexilearn";
        using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
        {
            byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(email + "|" + purpose + "|" + code));
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
            return sb.ToString();
        }
    }
}
