using System;
using System.Data;

/// <summary>
/// The course forum. Members: read, post, reply, edit and delete their own, and report. Admins: moderate.
/// Hidden content is not shown to members. (Module: Forum)
/// </summary>
public static class ForumRepository
{
    // ================= Members =================
    public static DataTable GetPosts(int courseId, int max)
    {
        return Db.Query(
            "SELECT TOP (@n) p.PostID, p.Title, LEFT(p.Body, 180) AS Snippet, p.PostDate, u.FullName, " +
            "(SELECT COUNT(*) FROM ForumReplies r WHERE r.PostID = p.PostID AND r.IsHidden = 0) AS ReplyCount " +
            "FROM ForumPosts p INNER JOIN Users u ON u.UserID = p.UserID WHERE p.CourseID = @c AND p.IsHidden = 0 ORDER BY p.PostDate DESC, p.PostID DESC",
            Db.P("@c", courseId), Db.P("@n", max));
    }

    public static DataRow GetPost(int postId)
    {
        DataTable t = Db.Query(
            "SELECT p.PostID, p.UserID, p.CourseID, p.Title, p.Body, p.PostDate, p.IsHidden, u.FullName, c.Title AS CourseTitle " +
            "FROM ForumPosts p INNER JOIN Users u ON u.UserID = p.UserID INNER JOIN Courses c ON c.CourseID = p.CourseID WHERE p.PostID = @id",
            Db.P("@id", postId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static DataTable GetReplies(int postId)
    {
        return Db.Query(
            "SELECT r.ReplyID, r.UserID, r.ReplyText, r.ReplyDate, u.FullName FROM ForumReplies r INNER JOIN Users u ON u.UserID = r.UserID " +
            "WHERE r.PostID = @id AND r.IsHidden = 0 ORDER BY r.ReplyDate, r.ReplyID",
            Db.P("@id", postId));
    }

    public static DataRow GetReply(int replyId)
    {
        DataTable t = Db.Query("SELECT ReplyID, PostID, UserID, ReplyText FROM ForumReplies WHERE ReplyID = @id", Db.P("@id", replyId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static int AddPost(int userId, int courseId, string title, string body)
    {
        object id = Db.Scalar("INSERT INTO ForumPosts (UserID, CourseID, Title, Body, PostDate, IsHidden) VALUES (@u, @c, @t, @b, @now, 0); SELECT SCOPE_IDENTITY();",
            Db.P("@u", userId), Db.P("@c", courseId), Db.P("@t", title), Db.P("@b", body), Db.P("@now", DateTime.Now));
        return Convert.ToInt32(id);
    }

    public static bool UpdatePost(int postId, int userId, string title, string body)
    {
        return Db.Execute("UPDATE ForumPosts SET Title = @t, Body = @b WHERE PostID = @id AND UserID = @u", Db.P("@t", title), Db.P("@b", body), Db.P("@id", postId), Db.P("@u", userId)) > 0;
    }

    public static bool DeletePost(int postId, int userId)
    {
        return Db.Execute("DELETE FROM ForumPosts WHERE PostID = @id AND UserID = @u", Db.P("@id", postId), Db.P("@u", userId)) > 0;
    }

    public static void AddReply(int postId, int userId, string text)
    {
        Db.Execute("INSERT INTO ForumReplies (PostID, UserID, ReplyText, ReplyDate, IsHidden) VALUES (@p, @u, @t, @now, 0)",
            Db.P("@p", postId), Db.P("@u", userId), Db.P("@t", text), Db.P("@now", DateTime.Now));
    }

    public static bool UpdateReply(int replyId, int userId, string text)
    {
        return Db.Execute("UPDATE ForumReplies SET ReplyText = @t WHERE ReplyID = @id AND UserID = @u", Db.P("@t", text), Db.P("@id", replyId), Db.P("@u", userId)) > 0;
    }

    public static bool DeleteReply(int replyId, int userId)
    {
        return Db.Execute("DELETE FROM ForumReplies WHERE ReplyID = @id AND UserID = @u", Db.P("@id", replyId), Db.P("@u", userId)) > 0;
    }

    /// <summary>INSERT: a report for the admins. The same member cannot report the same thing twice while it is still open.</summary>
    public static bool AddReport(string targetType, int targetId, int userId, string reason)
    {
        return Db.Execute(
            "IF NOT EXISTS (SELECT 1 FROM ForumReports WHERE TargetType = @ty AND TargetID = @id AND ReportedBy = @u AND Status = 'Open') " +
            "INSERT INTO ForumReports (TargetType, TargetID, ReportedBy, Reason, Status, CreatedAt) VALUES (@ty, @id, @u, @r, 'Open', @now)",
            Db.P("@ty", targetType), Db.P("@id", targetId), Db.P("@u", userId), Db.P("@r", reason), Db.P("@now", DateTime.Now)) > 0;
    }

    // ================= Admins =================
    public static DataTable GetOpenReports()
    {
        return Db.Query(
            "SELECT r.ReportID, r.TargetType, r.TargetID, r.Reason, r.CreatedAt, ru.FullName AS ReporterName, " +
            "CASE r.TargetType WHEN 'Post' THEN (SELECT p.Title + N': ' + LEFT(p.Body, 220) FROM ForumPosts p WHERE p.PostID = r.TargetID) " +
            "                  ELSE (SELECT LEFT(x.ReplyText, 260) FROM ForumReplies x WHERE x.ReplyID = r.TargetID) END AS Preview, " +
            "CASE r.TargetType WHEN 'Post' THEN (SELECT u.FullName FROM ForumPosts p INNER JOIN Users u ON u.UserID = p.UserID WHERE p.PostID = r.TargetID) " +
            "                  ELSE (SELECT u.FullName FROM ForumReplies x INNER JOIN Users u ON u.UserID = x.UserID WHERE x.ReplyID = r.TargetID) END AS AuthorName " +
            "FROM ForumReports r INNER JOIN Users ru ON ru.UserID = r.ReportedBy WHERE r.Status = 'Open' ORDER BY r.CreatedAt");
    }

    public static DataTable GetRecentPosts(int max)
    {
        return Db.Query(
            "SELECT TOP (@n) p.PostID, p.Title, LEFT(p.Body, 200) AS Snippet, p.PostDate, p.IsHidden, u.FullName, c.Title AS CourseTitle, " +
            "(SELECT COUNT(*) FROM ForumReplies r WHERE r.PostID = p.PostID) AS ReplyCount " +
            "FROM ForumPosts p INNER JOIN Users u ON u.UserID = p.UserID INNER JOIN Courses c ON c.CourseID = p.CourseID ORDER BY p.PostDate DESC, p.PostID DESC",
            Db.P("@n", max));
    }

    /// <summary>UPDATE: hides or shows a post or reply.</summary>
    public static void SetHidden(string targetType, int targetId, bool hidden)
    {
        if (targetType == "Post") Db.Execute("UPDATE ForumPosts SET IsHidden = @h WHERE PostID = @id", Db.P("@h", hidden), Db.P("@id", targetId));
        else Db.Execute("UPDATE ForumReplies SET IsHidden = @h WHERE ReplyID = @id", Db.P("@h", hidden), Db.P("@id", targetId));
    }

    /// <summary>DELETE: removes a post (with its replies) or one reply.</summary>
    public static void DeleteContent(string targetType, int targetId)
    {
        if (targetType == "Post") Db.Execute("DELETE FROM ForumPosts WHERE PostID = @id", Db.P("@id", targetId));
        else Db.Execute("DELETE FROM ForumReplies WHERE ReplyID = @id", Db.P("@id", targetId));
    }

    /// <summary>UPDATE: closes every open report about the same post or reply.</summary>
    public static void CloseReports(string targetType, int targetId, string status, int adminId)
    {
        Db.Execute("UPDATE ForumReports SET Status = @s, ReviewedBy = @a WHERE TargetType = @ty AND TargetID = @id AND Status = 'Open'",
            Db.P("@s", status), Db.P("@a", adminId), Db.P("@ty", targetType), Db.P("@id", targetId));
    }

    public static void DismissReport(int reportId, int adminId)
    {
        Db.Execute("UPDATE ForumReports SET Status = 'Dismissed', ReviewedBy = @a WHERE ReportID = @id", Db.P("@a", adminId), Db.P("@id", reportId));
    }
}
