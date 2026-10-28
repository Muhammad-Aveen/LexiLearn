using System;

/// <summary>INSERT messages sent from the Contact page. (Admins read them in a later stage.)</summary>
public static class ContactRepository
{
    public static void Add(string name, string email, string subject, string message)
    {
        Db.Execute(
            "INSERT INTO ContactMessages (Name, Email, Subject, Message, IsRead, CreatedAt) VALUES (@n, @e, @s, @m, 0, @now)",
            Db.P("@n", name), Db.P("@e", email), Db.P("@s", subject), Db.P("@m", message), Db.P("@now", DateTime.Now));
    }

    /// <summary>SELECT: messages for the admin inbox (newest first).</summary>
    public static System.Data.DataTable GetAll(bool unreadOnly)
    {
        return Db.Query("SELECT TOP 200 MessageID, Name, Email, Subject, Message, IsRead, CreatedAt FROM ContactMessages WHERE (@u = 0 OR IsRead = 0) ORDER BY CreatedAt DESC, MessageID DESC",
            Db.P("@u", unreadOnly ? 1 : 0));
    }

    public static void SetRead(int id, bool read)
    {
        Db.Execute("UPDATE ContactMessages SET IsRead = @r WHERE MessageID = @id", Db.P("@r", read), Db.P("@id", id));
    }

    public static void Delete(int id)
    {
        Db.Execute("DELETE FROM ContactMessages WHERE MessageID = @id", Db.P("@id", id));
    }
}
