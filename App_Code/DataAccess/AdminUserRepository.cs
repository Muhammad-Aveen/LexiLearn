using System;
using System.Data;
using System.Text;

/// <summary>Admin database work for people: members, admins and admin invitations.</summary>
public static class AdminUserRepository
{
    // ================= Members =================
    public static DataTable GetMembers(string search, string status)
    {
        StringBuilder sql = new StringBuilder(
            "SELECT TOP 300 u.UserID, u.FullName, u.Email, u.Status, u.IsEmailVerified, u.DateRegistered, u.LastLogin, " +
            "ISNULL(s.TotalXP, 0) AS TotalXP, ISNULL(s.Level, 1) AS Level, l.LanguageName " +
            "FROM Users u LEFT JOIN UserStats s ON s.UserID = u.UserID LEFT JOIN Languages l ON l.LanguageID = u.PreferredLanguageID " +
            "WHERE u.Role = 'Member' ");
        System.Collections.Generic.List<System.Data.SqlClient.SqlParameter> p = new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>();
        if (!string.IsNullOrEmpty(status)) { sql.Append("AND u.Status = @st "); p.Add(Db.P("@st", status)); }
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql.Append("AND (u.FullName LIKE @like OR u.Email LIKE @like) ");
            p.Add(Db.P("@like", "%" + search.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%"));
        }
        sql.Append("ORDER BY u.DateRegistered DESC");
        return Db.Query(sql.ToString(), p.ToArray());
    }

    public static void SetStatus(int userId, string status)
    {
        Db.Execute("UPDATE Users SET Status = @s WHERE UserID = @id", Db.P("@s", status), Db.P("@id", userId));
    }

    /// <summary>DELETE: removes a member and everything of theirs. (Their forum replies are removed first because of a database rule.)</summary>
    public static bool DeleteMember(int userId)
    {
        Db.Execute("DELETE FROM ForumReplies WHERE UserID = @id AND EXISTS (SELECT 1 FROM Users WHERE UserID = @id AND Role = 'Member')", Db.P("@id", userId));
        int rows = Db.Execute("DELETE FROM Users WHERE UserID = @id AND Role = 'Member'", Db.P("@id", userId));
        return rows > 0;
    }

    // ================= Admins =================
    public static DataTable GetAdmins()
    {
        return Db.Query(
            "SELECT UserID, FullName, Email, AdminLevel, Status, LastLogin, DateRegistered FROM Users WHERE Role = 'Admin' " +
            "ORDER BY CASE AdminLevel WHEN 'Owner' THEN 0 WHEN 'SuperAdmin' THEN 1 ELSE 2 END, FullName");
    }

    public static void SetAdminLevel(int userId, string level)
    {
        Db.Execute("UPDATE Users SET AdminLevel = @l WHERE UserID = @id AND Role = 'Admin'", Db.P("@l", level), Db.P("@id", userId));
    }

    /// <summary>UPDATE: the person stays registered as a normal member but is no longer an admin.</summary>
    public static void RemoveAdminRights(int userId)
    {
        Db.Execute("UPDATE Users SET Role = 'Member', AdminLevel = NULL, MustChangePassword = 0 WHERE UserID = @id", Db.P("@id", userId));
    }

    /// <summary>INSERT: a brand-new admin account (verified, must change the temporary password).</summary>
    public static int CreateAdminAccount(string fullName, string email, string passwordHash)
    {
        object id = Db.Scalar(
            "INSERT INTO Users (FullName, Email, PasswordHash, Role, AdminLevel, Status, IsEmailVerified, MustChangePassword, DateRegistered) " +
            "VALUES (@n, @e, @p, 'Admin', 'Admin', 'Active', 1, 1, @now); SELECT SCOPE_IDENTITY();",
            Db.P("@n", fullName), Db.P("@e", email), Db.P("@p", passwordHash), Db.P("@now", DateTime.Now));
        int userId = Convert.ToInt32(id);
        Db.Execute("INSERT INTO UserStats (UserID) VALUES (@id)", Db.P("@id", userId));
        return userId;
    }

    /// <summary>UPDATE: an existing member becomes an admin and keeps their own password.</summary>
    public static void PromoteToAdmin(int userId)
    {
        Db.Execute("UPDATE Users SET Role = 'Admin', AdminLevel = 'Admin', Status = 'Active', IsEmailVerified = 1 WHERE UserID = @id", Db.P("@id", userId));
    }

    public static void UpdateName(int userId, string fullName)
    {
        Db.Execute("UPDATE Users SET FullName = @n WHERE UserID = @id", Db.P("@n", fullName), Db.P("@id", userId));
    }

    // ================= Invitations =================
    public static int CreateInvitation(string email, string tokenHash, int invitedBy, DateTime expires)
    {
        object id = Db.Scalar(
            "INSERT INTO AdminInvitations (Email, TokenHash, InvitedBy, ExpiresAt, Status, CreatedAt) VALUES (@e, @h, @by, @x, 'Pending', @now); SELECT SCOPE_IDENTITY();",
            Db.P("@e", email), Db.P("@h", tokenHash), Db.P("@by", invitedBy), Db.P("@x", expires), Db.P("@now", DateTime.Now));
        return Convert.ToInt32(id);
    }

    public static DataTable GetInvitations()
    {
        return Db.Query(
            "SELECT TOP 30 i.InvitationID, i.Email, i.CreatedAt, i.ExpiresAt, i.AcceptedAt, u.FullName AS InvitedByName, " +
            "CASE WHEN i.Status = 'Pending' AND i.ExpiresAt < @now THEN 'Expired' ELSE i.Status END AS EffectiveStatus " +
            "FROM AdminInvitations i LEFT JOIN Users u ON u.UserID = i.InvitedBy ORDER BY i.CreatedAt DESC",
            Db.P("@now", DateTime.Now));
    }

    public static DataRow GetInvitation(int id)
    {
        DataTable t = Db.Query("SELECT InvitationID, Email, InvitedBy, ExpiresAt, Status FROM AdminInvitations WHERE InvitationID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static DataRow FindInvitation(string tokenHash)
    {
        DataTable t = Db.Query("SELECT InvitationID, Email, InvitedBy, ExpiresAt, Status FROM AdminInvitations WHERE TokenHash = @h", Db.P("@h", tokenHash));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static void SetInvitationStatus(int id, string status)
    {
        Db.Execute("UPDATE AdminInvitations SET Status = @s, AcceptedAt = CASE WHEN @s = 'Accepted' THEN @now ELSE AcceptedAt END WHERE InvitationID = @id",
            Db.P("@s", status), Db.P("@now", DateTime.Now), Db.P("@id", id));
    }

    public static void ReplaceToken(int id, string tokenHash, DateTime expires)
    {
        Db.Execute("UPDATE AdminInvitations SET TokenHash = @h, ExpiresAt = @x, Status = 'Pending', CreatedAt = @now WHERE InvitationID = @id",
            Db.P("@h", tokenHash), Db.P("@x", expires), Db.P("@now", DateTime.Now), Db.P("@id", id));
    }

    public static void RevokePendingFor(string email)
    {
        Db.Execute("UPDATE AdminInvitations SET Status = 'Revoked' WHERE Email = @e AND Status = 'Pending'", Db.P("@e", email));
    }
}
