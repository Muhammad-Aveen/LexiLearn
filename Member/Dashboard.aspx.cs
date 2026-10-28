using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// Member home: streak, level, daily goal, continue card, flashcards due, word of the day, daily challenge,
/// weekly XP, latest badges, courses and recommendations. Everything is SELECT-ed for the signed-in member.
/// </summary>
public partial class Member_Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        int userId = AuthService.CurrentUserId;
        DataRow me = UserRepository.GetSummary(userId);
        if (me == null)
        {
            Response.Redirect("~/Account/Logout.aspx");
            return;
        }

        // Give any badge the member has earned since last time
        List<string> newBadges = BadgeService.CheckAndAward(userId);
        if (newBadges.Count > 0)
        {
            litBadge.Text = Server.HtmlEncode("New badge" + (newBadges.Count > 1 ? "s" : "") + " earned: " + BadgeService.Describe(newBadges) + "! See them in Progress.");
            pnlBadge.Visible = true;
        }

        // Greeting in the language the member is learning
        string code = me["LanguageCode"] == DBNull.Value ? "en-US" : Convert.ToString(me["LanguageCode"]);
        string fullName = Convert.ToString(me["FullName"]);
        litGreeting.Text = Server.HtmlEncode(ContentHelper.Greeting(code, DateTime.Now.Hour));
        litName.Text = Server.HtmlEncode(fullName.Split(' ')[0]);
        litLanguage.Text = Server.HtmlEncode(me["LanguageName"] == DBNull.Value ? "No language chosen" : Convert.ToString(me["LanguageName"]));
        litLevel.Text = Server.HtmlEncode(Convert.ToString(me["CurrentLevel"]));

        // Streak, XP and daily goal
        StatsInfo stats = GamificationService.GetStats(userId);
        litStreak.Text = stats.CurrentStreak + (stats.CurrentStreak == 1 ? " day" : " days");
        litLongest.Text = stats.LongestStreak + (stats.LongestStreak == 1 ? " day" : " days");
        litLevelNo.Text = stats.Level.ToString();
        litXp.Text = stats.TotalXP.ToString("N0");
        barLevel.Style["width"] = stats.LevelPercent + "%";
        litToNext.Text = stats.XpToNextLevel + " XP to level " + (stats.Level + 1);
        litGoal.Text = stats.TodayActivities + " / " + stats.DailyGoal;
        barGoal.Style["width"] = stats.GoalPercent + "%";

        rptWeek.DataSource = GamificationService.GetWeek(userId);
        rptWeek.DataBind();

        // Flashcards
        int saved = FlashcardRepository.CountSaved(userId);
        int due = FlashcardRepository.CountDue(userId);
        if (saved == 0)
        {
            litDue.Text = "No saved words yet";
            litDueText.Text = "Save words in your lessons, or add a whole course in one click.";
            lnkReview.InnerText = "Set up flashcards";
        }
        else if (due == 0)
        {
            litDue.Text = "All caught up";
            litDueText.Text = "You have " + saved + " saved words. Nothing is due today.";
            lnkReview.InnerText = "Practise anyway";
            lnkReview.HRef = "~/Member/Flashcards.aspx?all=1";
        }
        else
        {
            litDue.Text = due + (due == 1 ? " card due today" : " cards due today");
            litDueText.Text = "A quick review keeps your words fresh.";
            lnkReview.InnerText = "Start review";
        }

        // Courses
        DataTable mine = CourseRepository.GetMyCourses(userId);
        rptMyCourses.DataSource = mine;
        rptMyCourses.DataBind();
        pnlNoCourses.Visible = mine.Rows.Count == 0;

        // "Continue learning" = the most recently joined course that still has a lesson to do
        DataRow resume = null;
        foreach (DataRow r in mine.Rows)
        {
            if (r["NextLessonID"] != DBNull.Value) { resume = r; break; }
        }
        if (resume != null)
        {
            int done = Convert.ToInt32(resume["DoneLessons"]);
            int total = Convert.ToInt32(resume["TotalLessons"]);
            litContCourse.Text = Server.HtmlEncode(Convert.ToString(resume["Title"]));
            litContText.Text = done + " of " + total + " lessons finished";
            barCont.Style["width"] = ContentHelper.Percent(done, total) + "%";
            lnkContinue.HRef = ResolveUrl("~/Member/Lesson.aspx?id=" + Convert.ToInt32(resume["NextLessonID"]));
            lnkContinue.InnerText = done == 0 ? "Start the first lesson" : "Resume lesson";
        }
        else
        {
            litContCourse.Text = mine.Rows.Count == 0 ? "Pick your first course" : "You finished every lesson. Great work!";
            litContText.Text = mine.Rows.Count == 0 ? "Choose a language and start with a short lesson." : "Try another course to keep your streak going.";
            barCont.Style["width"] = mine.Rows.Count == 0 ? "0%" : "100%";
            lnkContinue.HRef = ResolveUrl("~/Public/Courses.aspx");
            lnkContinue.InnerText = "Browse courses";
        }

        // Word of the day (in the member's main language when possible)
        int preferred = me["PreferredLanguageID"] == DBNull.Value ? 0 : Convert.ToInt32(me["PreferredLanguageID"]);
        DataRow wotd = GameRepository.GetWordOfTheDay(preferred);
        if (wotd == null)
        {
            pnlWotd.Visible = false;
        }
        else
        {
            litWord.Text = Server.HtmlEncode(Convert.ToString(wotd["Word"]));
            litWordPron.Text = Server.HtmlEncode(wotd["Pronunciation"] == DBNull.Value ? "" : Convert.ToString(wotd["Pronunciation"]));
            litWordMeaning.Text = Server.HtmlEncode(Convert.ToString(wotd["Translation"]));
            btnWotdListen.Attributes["data-speak"] = Convert.ToString(wotd["Word"]);
            btnWotdListen.Attributes["data-lang"] = Convert.ToString(wotd["LanguageCode"]);
            btnWotdListen.Attributes["data-note"] = "wotdNote";
            ViewState["WotdId"] = Convert.ToInt32(wotd["VocabID"]);
        }

        // Daily challenge
        litDailyState.Text = GameRepository.CountToday(userId, "daily") > 0
            ? "Done today. Replay for fun (no extra XP)."
            : "Not done yet today. Get all five right for a bonus.";

        // Latest badges
        DataTable badges = BadgeService.GetLatest(userId, 3);
        rptBadges.DataSource = badges;
        rptBadges.DataBind();
        pnlNoBadges.Visible = badges.Rows.Count == 0;

        // Recommendations (prefer the language they chose)
        DataTable recs = CourseRepository.GetRecommended(userId, preferred);
        rptRecs.DataSource = recs;
        rptRecs.DataBind();
        pnlNoRecs.Visible = recs.Rows.Count == 0;
    }

    /// <summary>INSERT: saves the word of the day for flashcard review.</summary>
    protected void btnSaveWotd_Click(object sender, EventArgs e)
    {
        object id = ViewState["WotdId"];
        if (id == null) return;
        LessonRepository.SaveWord(AuthService.CurrentUserId, Convert.ToInt32(id));
        litWotdMsg.Text = Server.HtmlEncode("Saved to your flashcards!");
    }
}
