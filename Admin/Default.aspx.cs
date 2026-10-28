using System;
using System.Data;
using System.Text;
using System.Web;

/// <summary>Admin dashboard: counters, new-member chart, popular courses, recent activity and things that need attention (all SELECT).</summary>
public partial class Admin_Default : AdminPage
{
    private int maxEnrolled = 1;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        litName.Text = Server.HtmlEncode(Me.FullName + " (" + AdminTeamService.LevelName(Level) + ")");
        litLevel.Text = AdminTeamService.LevelName(Level);

        DataRow c = AdminStatsRepository.GetCounts();
        litMembers.Text = Convert.ToInt32(c["Members"]).ToString("N0");
        litNew.Text = Convert.ToString(c["NewThisWeek"]);
        litActive.Text = Convert.ToString(c["ActiveToday"]);
        litEnrol.Text = Convert.ToInt32(c["Enrolments"]).ToString("N0");
        litCourses.Text = Convert.ToString(c["PublishedCourses"]);
        litReports.Text = Convert.ToString(c["OpenReports"]);
        litAttnReports.Text = Convert.ToString(c["OpenReports"]);
        litAttnMessages.Text = Convert.ToString(c["UnreadMessages"]);
        litAttnCourses.Text = Convert.ToString(c["DraftCourses"]);
        litAttnLessons.Text = Convert.ToString(c["DraftLessons"]);

        litChart.Text = BuildChart(AdminStatsRepository.GetSignups());

        DataTable popular = AdminStatsRepository.GetPopularCourses(5);
        foreach (DataRow r in popular.Rows) { int n = Convert.ToInt32(r["Enrolled"]); if (n > maxEnrolled) maxEnrolled = n; }
        rptPopular.DataSource = popular;
        rptPopular.DataBind();

        DataTable log = AdminLog.GetRecent(8, "");
        rptActivity.DataSource = log;
        rptActivity.DataBind();
        pnlNoActivity.Visible = log.Rows.Count == 0;
    }

    /// <summary>A small SVG line chart of new members per week.</summary>
    private static string BuildChart(int[] weeks)
    {
        int max = 1;
        foreach (int w in weeks) { if (w > max) max = w; }
        StringBuilder points = new StringBuilder();
        StringBuilder dots = new StringBuilder();
        for (int i = 0; i < weeks.Length; i++)
        {
            double x = 20 + i * (260.0 / (weeks.Length - 1));
            double y = 100 - (weeks[i] * 80.0 / max);
            string xs = x.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            string ys = y.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            if (i > 0) points.Append(' ');
            points.Append(xs).Append(',').Append(ys);
            dots.Append("<circle cx=\"").Append(xs).Append("\" cy=\"").Append(ys).Append("\" r=\"4\" fill=\"#fff\" stroke=\"#2BB6A3\" stroke-width=\"3\"><title>")
                .Append(weeks[i]).Append(" new members</title></circle>");
        }
        return "<svg class=\"chart\" viewBox=\"0 0 300 130\" role=\"img\" aria-label=\"New members per week for the last 8 weeks\">" +
               "<line x1=\"20\" y1=\"100\" x2=\"280\" y2=\"100\" stroke=\"#DDD8EE\" stroke-width=\"1\" />" +
               "<polyline points=\"" + points + "\" fill=\"none\" stroke=\"#2BB6A3\" stroke-width=\"4\" stroke-linecap=\"round\" stroke-linejoin=\"round\" />" +
               dots + "<text x=\"20\" y=\"122\" font-size=\"10\" fill=\"#4B4777\">8 weeks ago</text><text x=\"280\" y=\"122\" font-size=\"10\" fill=\"#4B4777\" text-anchor=\"end\">this week</text></svg>";
    }

    protected int BarWidth(object enrolled)
    {
        int n = Convert.ToInt32(enrolled);
        return n == 0 ? 3 : Math.Max(6, n * 100 / maxEnrolled);
    }

    protected string DetailText(object details)
    {
        string d = details == null || details == DBNull.Value ? "" : Convert.ToString(details);
        return d.Length == 0 ? "" : ": " + HttpUtility.HtmlEncode(d.Length > 60 ? d.Substring(0, 60) + "..." : d);
    }
}
