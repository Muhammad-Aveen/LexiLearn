using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// All database work for user accounts: register, verify, login attempts, onboarding.
/// (Module: User Registration and Authentication)
/// </summary>
public static class UserRepository
{
    /// <summary>Returned by RegisterPending when the email already belongs to a verified account.</summary>
    public const string ErrEmailTaken = "EMAIL_TAKEN";

    private const string SelectColumns =
        "SELECT UserID, FullName, Email, PasswordHash, Role, AdminLevel, Status, IsEmailVerified, " +
        "MustChangePassword, FailedLoginCount, LockoutUntil FROM Users ";

    public static string NormalizeEmail(string email)
    {
        return (email ?? "").Trim().ToLowerInvariant();
    }

    public static UserInfo GetByEmail(string email)
    {
        DataTable t = Db.Query(SelectColumns + "WHERE Email = @e", Db.P("@e", NormalizeEmail(email)));
        return t.Rows.Count == 0 ? null : FromRow(t.Rows[0]);
    }

    public static UserInfo GetById(int userId)
    {
        DataTable t = Db.Query(SelectColumns + "WHERE UserID = @id", Db.P("@id", userId));
        return t.Rows.Count == 0 ? null : FromRow(t.Rows[0]);
    }

    private static UserInfo FromRow(DataRow r)
    {
        UserInfo u = new UserInfo();
        u.UserID = (int)r["UserID"];
        u.FullName = (string)r["FullName"];
        u.Email = (string)r["Email"];
        u.PasswordHash = (string)r["PasswordHash"];
        u.Role = (string)r["Role"];
        u.AdminLevel = r["AdminLevel"] == DBNull.Value ? null : (string)r["AdminLevel"];
        u.Status = (string)r["Status"];
        u.IsEmailVerified = (bool)r["IsEmailVerified"];
        u.MustChangePassword = (bool)r["MustChangePassword"];
        u.FailedLoginCount = (int)r["FailedLoginCount"];
        u.LockoutUntil = r["LockoutUntil"] == DBNull.Value ? (DateTime?)null : (DateTime)r["LockoutUntil"];
        return u;
    }

    /// <summary>
    /// INSERT: creates a new member in "Pending" state (not yet verified by OTP).
    /// If the same email registered before but never verified, the old pending row is updated instead.
    /// Returns null on success, or an error message to show the user.
    /// </summary>
    public static string RegisterPending(string fullName, string email, string passwordHash, int languageId, int dailyGoal)
    {
        email = NormalizeEmail(email);
        UserInfo existing = GetByEmail(email);

        if (existing != null && existing.IsEmailVerified)
            return ErrEmailTaken;

        try
        {
            if (existing != null)
            {
                Db.Execute("UPDATE Users SET FullName = @n, PasswordHash = @p, PreferredLanguageID = @l, DailyGoal = @g WHERE UserID = @id",
                    Db.P("@n", fullName), Db.P("@p", passwordHash), Db.P("@l", languageId), Db.P("@g", dailyGoal), Db.P("@id", existing.UserID));
            }
            else
            {
                Db.Execute("INSERT INTO Users (FullName, Email, PasswordHash, Role, Status, IsEmailVerified, PreferredLanguageID, DailyGoal, DateRegistered) " +
                           "VALUES (@n, @e, @p, 'Member', 'Pending', 0, @l, @g, @now)",
                    Db.P("@n", fullName), Db.P("@e", email), Db.P("@p", passwordHash), Db.P("@l", languageId), Db.P("@g", dailyGoal), Db.P("@now", DateTime.Now));
            }
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601) return ErrEmailTaken;
            throw;
        }
        return null;
    }

    /// <summary>UPDATE: marks the email as verified, activates the account and creates its stats row.</summary>
    public static void MarkVerified(string email)
    {
        email = NormalizeEmail(email);
        Db.Execute(
            "UPDATE Users SET IsEmailVerified = 1, Status = 'Active' WHERE Email = @e AND Status <> 'Suspended'; " +
            "IF NOT EXISTS (SELECT 1 FROM UserStats s INNER JOIN Users u ON u.UserID = s.UserID WHERE u.Email = @e) " +
            "INSERT INTO UserStats (UserID) SELECT UserID FROM Users WHERE Email = @e;",
            Db.P("@e", email));
    }

    /// <summary>UPDATE: sets a new password hash and clears any login lock.</summary>
    public static void SetPassword(string email, string passwordHash)
    {
        Db.Execute("UPDATE Users SET PasswordHash = @h, FailedLoginCount = 0, LockoutUntil = NULL, MustChangePassword = 0 WHERE Email = @e",
            Db.P("@h", passwordHash), Db.P("@e", NormalizeEmail(email)));
    }

    /// <summary>Adds one failed attempt; after 5 failures the account is locked for 15 minutes.</summary>
    public static void RegisterFailedLogin(int userId)
    {
        Db.Execute(
            "UPDATE Users SET FailedLoginCount = FailedLoginCount + 1, " +
            "LockoutUntil = CASE WHEN FailedLoginCount + 1 >= @max THEN @until ELSE LockoutUntil END WHERE UserID = @id",
            Db.P("@max", AuthService.MaxFailedLogins),
            Db.P("@until", DateTime.Now.AddMinutes(AuthService.LockoutMinutes)),
            Db.P("@id", userId));
    }

    public static void ClearLockout(int userId)
    {
        Db.Execute("UPDATE Users SET FailedLoginCount = 0, LockoutUntil = NULL WHERE UserID = @id", Db.P("@id", userId));
    }

    public static void RegisterSuccessfulLogin(int userId)
    {
        Db.Execute("UPDATE Users SET FailedLoginCount = 0, LockoutUntil = NULL, LastLogin = @now WHERE UserID = @id",
            Db.P("@now", DateTime.Now), Db.P("@id", userId));
    }

    /// <summary>UPDATE: saves the first-time setup answers (level and reminder preferences).</summary>
    public static void SaveOnboarding(int userId, string level, bool reminderEnabled, TimeSpan? reminderTime)
    {
        object time = reminderTime.HasValue ? (object)reminderTime.Value : null;
        Db.Execute("UPDATE Users SET CurrentLevel = @lv, ReminderEnabled = @re, ReminderTime = @rt WHERE UserID = @id",
            Db.P("@lv", level), Db.P("@re", reminderEnabled), Db.P("@rt", time), Db.P("@id", userId));
    }

    /// <summary>SELECT: small summary used by the placeholder dashboard.</summary>
    public static DataRow GetSummary(int userId)
    {
        DataTable t = Db.Query(
            "SELECT u.FullName, u.CurrentLevel, u.DailyGoal, u.ReminderEnabled, u.PreferredLanguageID, l.LanguageName, l.LanguageCode " +
            "FROM Users u LEFT JOIN Languages l ON l.LanguageID = u.PreferredLanguageID WHERE u.UserID = @id",
            Db.P("@id", userId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>SELECT: everything shown on the profile form.</summary>
    public static DataRow GetProfile(int userId)
    {
        DataTable t = Db.Query(
            "SELECT FullName, Email, PreferredLanguageID, CurrentLevel, DailyGoal, ReminderEnabled, ReminderTime, ShowOnLeaderboard FROM Users WHERE UserID = @id",
            Db.P("@id", userId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>UPDATE: saves the profile form.</summary>
    public static void UpdateProfile(int userId, string fullName, int languageId, string level, int dailyGoal, bool reminderEnabled, TimeSpan? reminderTime, bool showOnLeaderboard)
    {
        object time = reminderTime.HasValue ? (object)reminderTime.Value : null;
        Db.Execute(
            "UPDATE Users SET FullName = @n, PreferredLanguageID = @l, CurrentLevel = @lv, DailyGoal = @g, ReminderEnabled = @re, ReminderTime = @rt, ShowOnLeaderboard = @lb WHERE UserID = @id",
            Db.P("@n", fullName), Db.P("@l", languageId), Db.P("@lv", level), Db.P("@g", dailyGoal),
            Db.P("@re", reminderEnabled), Db.P("@rt", time), Db.P("@lb", showOnLeaderboard), Db.P("@id", userId));
    }

    /// <summary>UPDATE: changes the password after checking the current one. Returns null on success, or an error message.</summary>
    public static string ChangePassword(int userId, string currentPassword, string newPassword)
    {
        UserInfo user = GetById(userId);
        if (user == null) return "Account not found.";
        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash)) return "Your current password is not correct.";
        SetPassword(user.Email, PasswordHasher.Hash(newPassword));
        return null;
    }
}
