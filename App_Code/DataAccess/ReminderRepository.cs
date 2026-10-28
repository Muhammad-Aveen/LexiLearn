using System;
using System.Data;

/// <summary>Database work for the reminder system (SELECT and UPDATE).</summary>
public static class ReminderRepository
{
    /// <summary>
    /// Members whose daily reminder is due: reminders on, their chosen time has passed (within the last 3 hours),
    /// nothing sent yet today, and they have not practised today. force = true ignores the time and the "sent today" rule.
    /// </summary>
    public static DataTable GetDailyCandidates(DateTime now, bool force)
    {
        return Db.Query(
            "SELECT u.UserID, u.FullName, u.Email, l.LanguageName, " +
            "CASE WHEN s.LastActivityDate >= DATEADD(DAY, -1, @today) THEN ISNULL(s.CurrentStreak, 0) ELSE 0 END AS Streak " +
            "FROM Users u LEFT JOIN UserStats s ON s.UserID = u.UserID LEFT JOIN Languages l ON l.LanguageID = u.PreferredLanguageID " +
            "WHERE u.Role = 'Member' AND u.Status = 'Active' AND u.IsEmailVerified = 1 AND u.ReminderEnabled = 1 " +
            "AND (@force = 1 OR (u.ReminderTime IS NOT NULL AND (u.LastReminderSent IS NULL OR u.LastReminderSent < @today) " +
            "     AND u.ReminderTime <= @nowTime AND DATEDIFF(MINUTE, u.ReminderTime, @nowTime) <= 180)) " +
            "AND NOT EXISTS (SELECT 1 FROM DailyActivity d WHERE d.UserID = u.UserID AND d.ActivityDate = @today AND d.ActivitiesCompleted > 0)",
            Db.P("@today", now.Date), Db.P("@nowTime", now.TimeOfDay), Db.P("@force", force ? 1 : 0));
    }

    /// <summary>
    /// Members with a streak of 2+ days who were active yesterday but not yet today, between 6 pm and 11 pm
    /// (any time when force = true), and who have not already been warned today.
    /// </summary>
    public static DataTable GetStreakCandidates(DateTime now, bool force, string noticeTitle)
    {
        return Db.Query(
            "SELECT u.UserID, u.FullName, u.Email, s.CurrentStreak AS Streak " +
            "FROM Users u INNER JOIN UserStats s ON s.UserID = u.UserID " +
            "WHERE u.Role = 'Member' AND u.Status = 'Active' AND u.IsEmailVerified = 1 AND u.ReminderEnabled = 1 " +
            "AND s.CurrentStreak >= 2 AND s.LastActivityDate = DATEADD(DAY, -1, @today) " +
            "AND (@force = 1 OR (@nowTime >= @from AND @nowTime < @to)) " +
            "AND (@force = 1 OR NOT EXISTS (SELECT 1 FROM Notifications n WHERE n.UserID = u.UserID AND n.Title = @title AND n.CreatedAt >= @today))",
            Db.P("@today", now.Date), Db.P("@nowTime", now.TimeOfDay), Db.P("@force", force ? 1 : 0),
            Db.P("@from", new TimeSpan(18, 0, 0)), Db.P("@to", new TimeSpan(23, 0, 0)), Db.P("@title", noticeTitle));
    }

    public static void MarkDailySent(int userId, DateTime day)
    {
        Db.Execute("UPDATE Users SET LastReminderSent = @d WHERE UserID = @id", Db.P("@d", day.Date), Db.P("@id", userId));
    }

    /// <summary>What the browser needs to know to show an optional pop-up reminder.</summary>
    public static DataRow GetClientInfo(int userId)
    {
        DataTable t = Db.Query(
            "SELECT u.ReminderEnabled, u.ReminderTime, " +
            "CASE WHEN EXISTS (SELECT 1 FROM DailyActivity d WHERE d.UserID = u.UserID AND d.ActivityDate = @today AND d.ActivitiesCompleted > 0) THEN 1 ELSE 0 END AS Practised " +
            "FROM Users u WHERE u.UserID = @id AND u.Role = 'Member'",
            Db.P("@id", userId), Db.P("@today", DateTime.Today));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>Numbers for the admin reminders page.</summary>
    public static DataRow GetStats(string streakTitle)
    {
        DataTable t = Db.Query(
            "SELECT " +
            "(SELECT COUNT(*) FROM Users WHERE Role = 'Member' AND Status = 'Active' AND ReminderEnabled = 1) AS Enabled, " +
            "(SELECT COUNT(*) FROM Users u WHERE u.Role = 'Member' AND u.Status = 'Active' AND u.ReminderEnabled = 1 " +
            "   AND EXISTS (SELECT 1 FROM DailyActivity d WHERE d.UserID = u.UserID AND d.ActivityDate = @today AND d.ActivitiesCompleted > 0)) AS PractisedToday, " +
            "(SELECT COUNT(*) FROM Users WHERE LastReminderSent = @today) AS DailySentToday, " +
            "(SELECT COUNT(*) FROM Notifications WHERE Title = @title AND CreatedAt >= @today) AS StreakSentToday",
            Db.P("@today", DateTime.Today), Db.P("@title", streakTitle));
        return t.Rows[0];
    }
}
