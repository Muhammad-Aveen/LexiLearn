using System;
using System.Data;

/// <summary>Numbers and chart data for the admin dashboard (SELECT only).</summary>
public static class AdminStatsRepository
{
    public static DataRow GetCounts()
    {
        DataTable t = Db.Query(
            "SELECT " +
            "(SELECT COUNT(*) FROM Users WHERE Role = 'Member' AND IsEmailVerified = 1) AS Members, " +
            "(SELECT COUNT(*) FROM Users WHERE Role = 'Member' AND IsEmailVerified = 1 AND DateRegistered >= @week) AS NewThisWeek, " +
            "(SELECT COUNT(DISTINCT UserID) FROM DailyActivity WHERE ActivityDate = @today) AS ActiveToday, " +
            "(SELECT COUNT(*) FROM Enrollments) AS Enrolments, " +
            "(SELECT COUNT(*) FROM Courses WHERE IsPublished = 1) AS PublishedCourses, " +
            "(SELECT COUNT(*) FROM ForumReports WHERE Status = 'Open') AS OpenReports, " +
            "(SELECT COUNT(*) FROM ContactMessages WHERE IsRead = 0) AS UnreadMessages, " +
            "(SELECT COUNT(*) FROM Courses WHERE IsPublished = 0) AS DraftCourses, " +
            "(SELECT COUNT(*) FROM Lessons WHERE IsPublished = 0) AS DraftLessons, " +
            "(SELECT COUNT(*) FROM Users WHERE Role = 'Admin') AS Admins",
            Db.P("@week", DateTime.Today.AddDays(-6)), Db.P("@today", DateTime.Today));
        return t.Rows[0];
    }

    /// <summary>New members in each of the last 8 weeks, oldest first.</summary>
    public static int[] GetSignups()
    {
        int[] weeks = new int[8];
        DataTable t = Db.Query(
            "SELECT DATEDIFF(DAY, CAST(DateRegistered AS DATE), @today) / 7 AS Bucket, COUNT(*) AS N FROM Users " +
            "WHERE Role = 'Member' AND IsEmailVerified = 1 AND CAST(DateRegistered AS DATE) > DATEADD(DAY, -56, @today) " +
            "GROUP BY DATEDIFF(DAY, CAST(DateRegistered AS DATE), @today) / 7",
            Db.P("@today", DateTime.Today));
        foreach (DataRow r in t.Rows)
        {
            int bucket = Convert.ToInt32(r["Bucket"]);
            if (bucket >= 0 && bucket < 8) weeks[7 - bucket] = Convert.ToInt32(r["N"]);
        }
        return weeks;
    }

    public static DataTable GetPopularCourses(int max)
    {
        return Db.Query(
            "SELECT TOP (@n) c.Title, l.NativeName, COUNT(e.EnrollmentID) AS Enrolled FROM Courses c " +
            "INNER JOIN Languages l ON l.LanguageID = c.LanguageID LEFT JOIN Enrollments e ON e.CourseID = c.CourseID " +
            "WHERE c.IsPublished = 1 GROUP BY c.CourseID, c.Title, l.NativeName ORDER BY COUNT(e.EnrollmentID) DESC, c.Title",
            Db.P("@n", max));
    }
}
