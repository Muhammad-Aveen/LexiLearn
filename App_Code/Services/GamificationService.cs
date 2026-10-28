using System;
using System.Collections.Generic;
using System.Data;

/// <summary>Numbers shown on the dashboard.</summary>
public class StatsInfo
{
    public int TotalXP { get; set; }
    public int Level { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int TodayActivities { get; set; }
    public int DailyGoal { get; set; }
    public int XpIntoLevel { get; set; }
    public int XpToNextLevel { get; set; }
    public int LevelPercent { get; set; }
    public int GoalPercent { get; set; }
}

/// <summary>One bar of the "This week" chart.</summary>
public class DayBar
{
    public string Label { get; set; }
    public int Xp { get; set; }
    public int Percent { get; set; }
    public bool IsToday { get; set; }
}

/// <summary>
/// XP, levels and daily streaks. (Stage 2 gives XP for finishing lessons; stage 3 adds
/// flashcards, quizzes, games, badges and the leaderboard on top of this.)
/// </summary>
public static class GamificationService
{
    public const int XpPerLevel = 300;
    public const int XpForLesson = 20;

    /// <summary>
    /// Adds XP and counts one finished activity for today. Also keeps the streak:
    /// activity yesterday = streak + 1, activity today already = unchanged, otherwise the streak restarts at 1.
    /// </summary>
    public static void AwardActivity(int userId, int xp)
    {
        Db.Execute(
            "DECLARE @today DATE = CAST(GETDATE() AS DATE); " +
            "DECLARE @last DATE, @streak INT, @longest INT, @newStreak INT; " +
            "IF NOT EXISTS (SELECT 1 FROM UserStats WHERE UserID = @u) INSERT INTO UserStats (UserID) VALUES (@u); " +
            "SELECT @last = LastActivityDate, @streak = CurrentStreak, @longest = LongestStreak FROM UserStats WHERE UserID = @u; " +
            "IF @last = @today SET @newStreak = @streak " +
            "ELSE IF @last = DATEADD(DAY, -1, @today) SET @newStreak = @streak + 1 " +
            "ELSE SET @newStreak = 1; " +
            "UPDATE DailyActivity SET XPEarned = XPEarned + @gain, ActivitiesCompleted = ActivitiesCompleted + 1 " +
            "WHERE UserID = @u AND ActivityDate = @today; " +
            "IF @@ROWCOUNT = 0 INSERT INTO DailyActivity (UserID, ActivityDate, XPEarned, ActivitiesCompleted) VALUES (@u, @today, @gain, 1); " +
            "UPDATE UserStats SET TotalXP = TotalXP + @gain, Level = ((TotalXP + @gain) / @perLevel) + 1, " +
            "CurrentStreak = @newStreak, LongestStreak = CASE WHEN @newStreak > @longest THEN @newStreak ELSE @longest END, " +
            "LastActivityDate = @today WHERE UserID = @u;",
            Db.P("@u", userId), Db.P("@gain", xp), Db.P("@perLevel", XpPerLevel));
    }

    /// <summary>SELECT: XP, level, streak (0 if it was broken) and today's progress towards the daily goal.</summary>
    public static StatsInfo GetStats(int userId)
    {
        DataTable t = Db.Query(
            "SELECT ISNULL(s.TotalXP, 0) AS TotalXP, ISNULL(s.LongestStreak, 0) AS LongestStreak, " +
            "CASE WHEN s.LastActivityDate >= DATEADD(DAY, -1, CAST(GETDATE() AS DATE)) THEN s.CurrentStreak ELSE 0 END AS Streak, " +
            "ISNULL((SELECT d.ActivitiesCompleted FROM DailyActivity d WHERE d.UserID = u.UserID AND d.ActivityDate = CAST(GETDATE() AS DATE)), 0) AS TodayActivities, " +
            "u.DailyGoal FROM Users u LEFT JOIN UserStats s ON s.UserID = u.UserID WHERE u.UserID = @u",
            Db.P("@u", userId));

        StatsInfo info = new StatsInfo();
        info.DailyGoal = 5;
        if (t.Rows.Count > 0)
        {
            DataRow r = t.Rows[0];
            info.TotalXP = Convert.ToInt32(r["TotalXP"]);
            info.LongestStreak = Convert.ToInt32(r["LongestStreak"]);
            info.CurrentStreak = r["Streak"] == DBNull.Value ? 0 : Convert.ToInt32(r["Streak"]);
            info.TodayActivities = Convert.ToInt32(r["TodayActivities"]);
            info.DailyGoal = Convert.ToInt32(r["DailyGoal"]);
        }
        info.Level = info.TotalXP / XpPerLevel + 1;
        info.XpIntoLevel = info.TotalXP % XpPerLevel;
        info.XpToNextLevel = XpPerLevel - info.XpIntoLevel;
        info.LevelPercent = info.XpIntoLevel * 100 / XpPerLevel;
        info.GoalPercent = info.DailyGoal <= 0 ? 0 : Math.Min(100, info.TodayActivities * 100 / info.DailyGoal);
        return info;
    }

    /// <summary>SELECT: XP earned on each of the last 7 days, ready for the bar chart.</summary>
    public static List<DayBar> GetWeek(int userId)
    {
        DateTime start = DateTime.Today.AddDays(-6);
        DataTable t = Db.Query(
            "SELECT ActivityDate, XPEarned FROM DailyActivity WHERE UserID = @u AND ActivityDate >= @from",
            Db.P("@u", userId), Db.P("@from", start));

        Dictionary<DateTime, int> xpByDay = new Dictionary<DateTime, int>();
        foreach (DataRow r in t.Rows) xpByDay[((DateTime)r["ActivityDate"]).Date] = Convert.ToInt32(r["XPEarned"]);

        int max = 0;
        for (int i = 0; i < 7; i++)
        {
            int v;
            if (xpByDay.TryGetValue(start.AddDays(i).Date, out v) && v > max) max = v;
        }

        List<DayBar> bars = new List<DayBar>();
        for (int i = 0; i < 7; i++)
        {
            DateTime day = start.AddDays(i);
            int xp;
            xpByDay.TryGetValue(day.Date, out xp);
            DayBar bar = new DayBar();
            bar.Label = day.ToString("ddd");
            bar.Xp = xp;
            bar.Percent = (xp == 0 || max == 0) ? 6 : 12 + (xp * 88 / max);
            bar.IsToday = (i == 6);
            bars.Add(bar);
        }
        return bars;
    }
}
