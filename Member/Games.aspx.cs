using System;
using System.Data;

/// <summary>Games hub: pick a course to practise with, then pick a game.</summary>
public partial class Member_Games : System.Web.UI.Page
{
    protected int SelectedCourse;

    protected void Page_Load(object sender, EventArgs e)
    {
        int userId = AuthService.CurrentUserId;
        DataTable mine = CourseRepository.GetMyCourses(userId);
        if (mine.Rows.Count == 0)
        {
            pnlNoCourse.Visible = true;
            pnlHub.Visible = false;
            return;
        }

        int requested;
        int.TryParse(Request.QueryString["course"], out requested);
        SelectedCourse = GameRepository.PickCourse(userId, requested);

        rptCourses.DataSource = mine;
        rptCourses.DataBind();

        litDaily.Text = GameRepository.CountToday(userId, "daily") > 0 ? "Done today. Replay for fun (no extra XP)." : "Not done yet today";
        litMatch.Text = BestText(userId, "match");
        litSentence.Text = BestText(userId, "sentence");
        litListening.Text = BestText(userId, "listening");
        litSpeed.Text = BestText(userId, "speed");
    }

    protected string GameUrl(string game)
    {
        return ResolveUrl("~/Member/Play.aspx?game=" + game + "&course=" + SelectedCourse);
    }

    protected string SelectedAttr(object courseId)
    {
        return Convert.ToInt32(courseId) == SelectedCourse ? "selected=\"selected\"" : "";
    }

    private static string BestText(int userId, string game)
    {
        int best = GameRepository.GetBest(userId, game);
        if (best < 0) return "Not played yet";
        switch (game)
        {
            case "match": return "Best: " + best + "% accuracy";
            case "sentence": return "Best: " + best + " of 5";
            case "listening": return "Best: " + best + " of 8";
            case "speed": return "Best: " + best + " correct";
        }
        return "Best: " + best;
    }
}
