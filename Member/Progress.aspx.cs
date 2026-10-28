using System;
using System.Collections.Generic;
using System.Data;

/// <summary>Progress overview: numbers, course progress, badges (earned and locked) and quiz history. All SELECT queries.</summary>
public partial class Member_Progress : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        int userId = AuthService.CurrentUserId;

        BadgeService.CheckAndAward(userId);                       // make sure nothing earned is missing
        Dictionary<string, int> m = BadgeService.GetMetrics(userId);
        StatsInfo stats = GamificationService.GetStats(userId);

        litLevel.Text = stats.Level.ToString();
        litXp.Text = stats.TotalXP.ToString("N0");
        litStreak.Text = stats.CurrentStreak + (stats.CurrentStreak == 1 ? " day" : " days");
        litLongest.Text = stats.LongestStreak + (stats.LongestStreak == 1 ? " day" : " days");
        litLessons.Text = m["LESSONS"].ToString();
        litCourses.Text = m["COURSES"].ToString();
        litSaved.Text = m["SAVED"].ToString();
        litMastered.Text = m["MASTERED"].ToString();
        litQuizzes.Text = m["QUIZ_PASS"].ToString();
        litPerfect.Text = m["QUIZ_PERFECT"].ToString();
        litGames.Text = m["GAMES"].ToString();
        int speed = GameRepository.GetBest(userId, "speed");
        litBest.Text = speed >= 0 ? "Best speed round: " + speed : "Try the Speed Round";

        DataTable courses = CourseRepository.GetMyCourses(userId);
        rptCourses.DataSource = courses;
        rptCourses.DataBind();
        pnlNoCourses.Visible = courses.Rows.Count == 0;

        DataTable badges = BadgeService.GetAllForUser(userId);
        rptBadges.DataSource = badges;
        rptBadges.DataBind();
        int earned = 0;
        foreach (DataRow r in badges.Rows) { if (Convert.ToInt32(r["IsEarned"]) == 1) earned++; }
        litBadgeCount.Text = earned + " of " + badges.Rows.Count + " earned";

        DataTable attempts = QuizRepository.GetRecentAttempts(userId, 10);
        rptAttempts.DataSource = attempts;
        rptAttempts.DataBind();
        pnlNoQuizzes.Visible = attempts.Rows.Count == 0;
    }

    protected string EarnedText(object date)
    {
        if (date == null || date == DBNull.Value) return "Locked";
        return "Earned " + Convert.ToDateTime(date).ToString("d MMM yyyy");
    }
}
