using System;
using System.Data;

/// <summary>Notifications shown in the bell menu: badges, announcements and admin messages.</summary>
public static class NotificationRepository
{
    public static void Add(int userId, string title, string message, string linkUrl)
    {
        Db.Execute("INSERT INTO Notifications (UserID, Title, Message, LinkURL, IsRead, CreatedAt) VALUES (@u, @t, @m, @l, 0, @now)",
            Db.P("@u", userId), Db.P("@t", Clip(title, 120)), Db.P("@m", Clip(message, 500)), Db.P("@l", linkUrl), Db.P("@now", DateTime.Now));
    }

    /// <summary>INSERT: one notification for every active member. Returns how many were sent.</summary>
    public static int SendToAllMembers(string title, string message, string linkUrl)
    {
        return Db.Execute(
            "INSERT INTO Notifications (UserID, Title, Message, LinkURL, IsRead, CreatedAt) " +
            "SELECT UserID, @t, @m, @l, 0, @now FROM Users WHERE Role = 'Member' AND Status = 'Active'",
            Db.P("@t", Clip(title, 120)), Db.P("@m", Clip(message, 500)), Db.P("@l", linkUrl), Db.P("@now", DateTime.Now));
    }

    public static DataTable GetForUser(int userId, int max)
    {
        return Db.Query("SELECT TOP (@n) NotificationID, Title, Message, LinkURL, IsRead, CreatedAt FROM Notifications WHERE UserID = @u ORDER BY CreatedAt DESC, NotificationID DESC",
            Db.P("@u", userId), Db.P("@n", max));
    }

    public static int CountUnread(int userId)
    {
        return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Notifications WHERE UserID = @u AND IsRead = 0", Db.P("@u", userId)));
    }

    public static void MarkAllRead(int userId)
    {
        Db.Execute("UPDATE Notifications SET IsRead = 1 WHERE UserID = @u AND IsRead = 0", Db.P("@u", userId));
    }

    public static void MarkRead(int userId, int id)
    {
        Db.Execute("UPDATE Notifications SET IsRead = 1 WHERE UserID = @u AND NotificationID = @id", Db.P("@u", userId), Db.P("@id", id));
    }

    public static void Delete(int userId, int id)
    {
        Db.Execute("DELETE FROM Notifications WHERE UserID = @u AND NotificationID = @id", Db.P("@u", userId), Db.P("@id", id));
    }

    public static void DeleteAll(int userId)
    {
        Db.Execute("DELETE FROM Notifications WHERE UserID = @u", Db.P("@u", userId));
    }

    private static string Clip(string text, int max)
    {
        text = text ?? "";
        return text.Length > max ? text.Substring(0, max) : text;
    }
}
