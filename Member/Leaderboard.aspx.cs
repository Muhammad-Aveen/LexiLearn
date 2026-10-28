using System;
using System.Collections.Generic;
using System.Data;

/// <summary>Top 10 learners this week or of all time (SELECT), plus where the signed-in member stands.</summary>
public partial class Member_Leaderboard : System.Web.UI.Page
{
    private bool weekly = true;

    protected void Page_Load(object sender, EventArgs e)
    {
        weekly = Request.QueryString["range"] != "all";
        if (IsPostBack) return;

        int userId = AuthService.CurrentUserId;
        List<LeaderRow> rows = LeaderboardRepository.GetTop(weekly, 10, userId);
        rptBoard.DataSource = rows;
        rptBoard.DataBind();
        pnlEmpty.Visible = rows.Count == 0;

        string range = weekly ? "this week" : "in total";
        int myXp = LeaderboardRepository.GetMyXp(weekly, userId);
        DataRow profile = UserRepository.GetProfile(userId);
        bool visible = profile != null && Convert.ToBoolean(profile["ShowOnLeaderboard"]);
        bool inTop = false;
        foreach (LeaderRow r in rows) { if (r.IsMe) inTop = true; }

        if (AuthService.IsAdmin) litMe.Text = "Admins are not listed on the leaderboard.";
        else if (!visible) litMe.Text = "You are hidden from the leaderboard. You can change this in your profile.";
        else if (myXp == 0) litMe.Text = "You have 0 XP " + range + ". Finish a lesson or play a game to get on the board.";
        else if (inTop) litMe.Text = "You are in the top 10 with " + myXp.ToString("N0") + " XP " + range + ". Keep going!";
        else litMe.Text = "You are number " + LeaderboardRepository.GetMyRank(weekly, myXp) + " with " + myXp.ToString("N0") + " XP " + range + ".";
    }

    protected string TabClass(bool weeklyTab)
    {
        return weeklyTab == weekly ? "active" : "";
    }
}
