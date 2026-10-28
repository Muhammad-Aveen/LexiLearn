using System;
using System.Collections.Generic;
using System.Data;

/// <summary>One line of the leaderboard.</summary>
public class LeaderRow
{
    public int Rank { get; set; }
    public string Name { get; set; }
    public int Level { get; set; }
    public int Xp { get; set; }
    public bool IsMe { get; set; }
}

/// <summary>
/// Leaderboard (SELECT). "This week" adds up the last 7 days of XP; "All time" uses total XP.
/// Only active members who have not switched the leaderboard off in their profile are listed, and only as "First L.".
/// </summary>
public static class LeaderboardRepository
{
    public static List<LeaderRow> GetTop(bool weekly, int max, int currentUserId)
    {
        DataTable t = weekly
            ? Db.Query(
                "SELECT TOP (@n) u.UserID, u.FullName, ISNULL(s.Level, 1) AS Level, SUM(d.XPEarned) AS XP " +
                "FROM DailyActivity d INNER JOIN Users u ON u.UserID = d.UserID LEFT JOIN UserStats s ON s.UserID = u.UserID " +
                "WHERE d.ActivityDate >= @from AND u.Role = 'Member' AND u.Status = 'Active' AND u.ShowOnLeaderboard = 1 " +
                "GROUP BY u.UserID, u.FullName, s.Level HAVING SUM(d.XPEarned) > 0 ORDER BY SUM(d.XPEarned) DESC, u.FullName",
                Db.P("@n", max), Db.P("@from", DateTime.Today.AddDays(-6)))
            : Db.Query(
                "SELECT TOP (@n) u.UserID, u.FullName, s.Level AS Level, s.TotalXP AS XP " +
                "FROM UserStats s INNER JOIN Users u ON u.UserID = s.UserID " +
                "WHERE s.TotalXP > 0 AND u.Role = 'Member' AND u.Status = 'Active' AND u.ShowOnLeaderboard = 1 " +
                "ORDER BY s.TotalXP DESC, u.FullName",
                Db.P("@n", max));

        List<LeaderRow> rows = new List<LeaderRow>();
        int rank = 1;
        foreach (DataRow r in t.Rows)
        {
            LeaderRow row = new LeaderRow();
            row.Rank = rank++;
            row.Name = ContentHelper.DisplayName(Convert.ToString(r["FullName"]));
            row.Level = Convert.ToInt32(r["Level"]);
            row.Xp = Convert.ToInt32(r["XP"]);
            row.IsMe = Convert.ToInt32(r["UserID"]) == currentUserId;
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>The member's own XP for the chosen range.</summary>
    public static int GetMyXp(bool weekly, int userId)
    {
        object v = weekly
            ? Db.Scalar("SELECT SUM(XPEarned) FROM DailyActivity WHERE UserID = @u AND ActivityDate >= @from",
                Db.P("@u", userId), Db.P("@from", DateTime.Today.AddDays(-6)))
            : Db.Scalar("SELECT TotalXP FROM UserStats WHERE UserID = @u", Db.P("@u", userId));
        return v == null ? 0 : Convert.ToInt32(v);
    }

    /// <summary>The member's place: 1 plus the number of listed members who have more XP.</summary>
    public static int GetMyRank(bool weekly, int myXp)
    {
        object n = weekly
            ? Db.Scalar(
                "SELECT COUNT(*) FROM (SELECT d.UserID FROM DailyActivity d INNER JOIN Users u ON u.UserID = d.UserID " +
                "WHERE d.ActivityDate >= @from AND u.Role = 'Member' AND u.Status = 'Active' AND u.ShowOnLeaderboard = 1 " +
                "GROUP BY d.UserID HAVING SUM(d.XPEarned) > @xp) x",
                Db.P("@from", DateTime.Today.AddDays(-6)), Db.P("@xp", myXp))
            : Db.Scalar(
                "SELECT COUNT(*) FROM UserStats s INNER JOIN Users u ON u.UserID = s.UserID " +
                "WHERE s.TotalXP > @xp AND u.Role = 'Member' AND u.Status = 'Active' AND u.ShowOnLeaderboard = 1",
                Db.P("@xp", myXp));
        return Convert.ToInt32(n) + 1;
    }
}
