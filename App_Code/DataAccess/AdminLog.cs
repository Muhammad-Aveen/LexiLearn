using System;
using System.Data;

/// <summary>
/// The admin activity log. Every add, edit, delete, publish and team change is recorded with who did it and when.
/// (The table has no foreign key on purpose, so the history survives even if an admin account is removed.)
/// </summary>
public static class AdminLog
{
    public static void Add(int adminId, string adminName, string action, string entityType, int? entityId, string details)
    {
        if (details != null && details.Length > 480) details = details.Substring(0, 480);
        Db.Execute(
            "INSERT INTO AdminActivityLog (AdminUserID, AdminName, Action, EntityType, EntityID, Details, CreatedAt) VALUES (@a, @n, @ac, @et, @ei, @d, @now)",
            Db.P("@a", adminId), Db.P("@n", adminName), Db.P("@ac", action), Db.P("@et", entityType),
            Db.P("@ei", entityId.HasValue ? (object)entityId.Value : null), Db.P("@d", details), Db.P("@now", DateTime.Now));
    }

    /// <summary>SELECT: the newest entries, optionally filtered by a word in the admin name, action or details.</summary>
    public static DataTable GetRecent(int max, string search)
    {
        string like = "%" + (search ?? "").Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
        return Db.Query(
            "SELECT TOP (@n) LogID, AdminName, Action, EntityType, EntityID, Details, CreatedAt FROM AdminActivityLog " +
            "WHERE (@s = '' OR AdminName LIKE @like OR Action LIKE @like OR Details LIKE @like OR EntityType LIKE @like) " +
            "ORDER BY CreatedAt DESC, LogID DESC",
            Db.P("@n", max), Db.P("@s", (search ?? "").Trim()), Db.P("@like", like));
    }
}
