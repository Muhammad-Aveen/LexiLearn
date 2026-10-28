using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// Badges. Each badge has a rule such as "STREAK:7" (a 7-day streak) stored in the Badges table.
/// After anything worth rewarding happens, CheckAndAward looks at the member's numbers and gives any new badges.
/// </summary>
public static class BadgeService
{
    /// <summary>SELECT: all the numbers badge rules and the progress page use, in one query.</summary>
    public static Dictionary<string, int> GetMetrics(int userId)
    {
        DataTable t = Db.Query(
            "SELECT " +
            "(SELECT COUNT(*) FROM LessonProgress WHERE UserID = @u) AS LESSONS, " +
            "(SELECT COUNT(*) FROM Enrollments e WHERE e.UserID = @u " +
            "   AND EXISTS (SELECT 1 FROM Lessons l WHERE l.CourseID = e.CourseID AND l.IsPublished = 1) " +
            "   AND NOT EXISTS (SELECT 1 FROM Lessons l WHERE l.CourseID = e.CourseID AND l.IsPublished = 1 " +
            "      AND NOT EXISTS (SELECT 1 FROM LessonProgress lp WHERE lp.UserID = @u AND lp.LessonID = l.LessonID))) AS COURSES, " +
            "(SELECT COUNT(*) FROM SavedWords WHERE UserID = @u) AS SAVED, " +
            "(SELECT COUNT(*) FROM SavedWords WHERE UserID = @u AND LastReviewed IS NOT NULL) AS REVIEWED, " +
            "(SELECT COUNT(*) FROM SavedWords WHERE UserID = @u AND Box = 5) AS MASTERED, " +
            "ISNULL((SELECT LongestStreak FROM UserStats WHERE UserID = @u), 0) AS STREAK, " +
            "ISNULL((SELECT TotalXP FROM UserStats WHERE UserID = @u), 0) AS XP, " +
            "(SELECT COUNT(*) FROM QuizAttempts qa INNER JOIN Quizzes q ON q.QuizID = qa.QuizID " +
            "   WHERE qa.UserID = @u AND qa.TotalQuestions > 0 AND qa.Score * 100 >= q.PassMark * qa.TotalQuestions) AS QUIZ_PASS, " +
            "(SELECT COUNT(*) FROM QuizAttempts WHERE UserID = @u AND TotalQuestions > 0 AND Score = TotalQuestions) AS QUIZ_PERFECT, " +
            "(SELECT COUNT(*) FROM GameResults WHERE UserID = @u) AS GAMES, " +
            "(SELECT COUNT(DISTINCT c.LanguageID) FROM Enrollments e INNER JOIN Courses c ON c.CourseID = e.CourseID WHERE e.UserID = @u) AS LANGS",
            Db.P("@u", userId));

        Dictionary<string, int> metrics = new Dictionary<string, int>();
        foreach (DataColumn col in t.Columns) metrics[col.ColumnName] = Convert.ToInt32(t.Rows[0][col]);
        return metrics;
    }

    /// <summary>Gives every badge the member has now earned. Returns the names of the NEW badges (empty if none).</summary>
    public static List<string> CheckAndAward(int userId)
    {
        List<string> earned = new List<string>();
        Dictionary<string, int> metrics = GetMetrics(userId);

        DataTable open = Db.Query(
            "SELECT b.BadgeID, b.Name, b.Description, b.Criteria FROM Badges b " +
            "WHERE NOT EXISTS (SELECT 1 FROM UserBadges ub WHERE ub.UserID = @u AND ub.BadgeID = b.BadgeID)",
            Db.P("@u", userId));

        foreach (DataRow row in open.Rows)
        {
            string[] rule = Convert.ToString(row["Criteria"]).Split(':');
            int needed, have;
            if (rule.Length != 2 || !int.TryParse(rule[1], out needed) || !metrics.TryGetValue(rule[0], out have)) continue;
            if (have < needed) continue;

            int badgeId = Convert.ToInt32(row["BadgeID"]);
            string name = Convert.ToString(row["Name"]);
            int added = Db.Execute(
                "IF NOT EXISTS (SELECT 1 FROM UserBadges WHERE UserID = @u AND BadgeID = @b) " +
                "INSERT INTO UserBadges (UserID, BadgeID, DateEarned) VALUES (@u, @b, @now)",
                Db.P("@u", userId), Db.P("@b", badgeId), Db.P("@now", DateTime.Now));
            if (added <= 0) continue;

            Db.Execute(
                "INSERT INTO Notifications (UserID, Title, Message, LinkURL, IsRead, CreatedAt) VALUES (@u, @t, @m, '~/Member/Progress.aspx', 0, @now)",
                Db.P("@u", userId), Db.P("@t", "Badge earned: " + name),
                Db.P("@m", Convert.ToString(row["Description"]) + ". Well done!"), Db.P("@now", DateTime.Now));
            earned.Add(name);
        }
        return earned;
    }

    /// <summary>SELECT: every badge with the date the member earned it (null if not yet).</summary>
    public static DataTable GetAllForUser(int userId)
    {
        return Db.Query(
            "SELECT b.BadgeID, b.Name, b.Description, b.IconKey, b.Criteria, ub.DateEarned, " +
            "CASE WHEN ub.UserBadgeID IS NULL THEN 0 ELSE 1 END AS IsEarned " +
            "FROM Badges b LEFT JOIN UserBadges ub ON ub.BadgeID = b.BadgeID AND ub.UserID = @u ORDER BY b.BadgeID",
            Db.P("@u", userId));
    }

    /// <summary>SELECT: the badges the member earned most recently.</summary>
    public static DataTable GetLatest(int userId, int max)
    {
        return Db.Query(
            "SELECT TOP (@n) b.Name, b.Description, b.IconKey, ub.DateEarned FROM UserBadges ub " +
            "INNER JOIN Badges b ON b.BadgeID = ub.BadgeID WHERE ub.UserID = @u ORDER BY ub.DateEarned DESC",
            Db.P("@u", userId), Db.P("@n", max));
    }

    /// <summary>Joins a list of badge names for a message: "A", "A and B", "A, B and C".</summary>
    public static string Describe(List<string> names)
    {
        if (names.Count == 0) return "";
        if (names.Count == 1) return names[0];
        return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
    }
}
