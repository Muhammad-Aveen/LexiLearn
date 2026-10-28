using System;
using System.Data;
using System.Web.UI;

/// <summary>Layout for the admin area: dark side menu with live counters, and the page on the right.</summary>
public partial class AdminMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        try
        {
            DataRow counts = AdminStatsRepository.GetCounts();
            litReports.Text = Badge(Convert.ToInt32(counts["OpenReports"]));
            litMessages.Text = Badge(Convert.ToInt32(counts["UnreadMessages"]));
        }
        catch (Exception)
        {
            // the counters are a nicety; never stop a page because of them
        }
    }

    private static string Badge(int n)
    {
        return n > 0 ? " <span class=\"count\">" + n + "</span>" : "";
    }

    protected string Active(params string[] pages)
    {
        string path = Request.Url.AbsolutePath;
        foreach (string page in pages)
        {
            if (path.EndsWith("/" + page, StringComparison.OrdinalIgnoreCase)) return "active";
        }
        return "";
    }

    /// <summary>Gives screen readers the "you are here" hint for the current menu link.</summary>
    protected string Current(params string[] pages)
    {
        return Active(pages).Length > 0 ? " aria-current=\"page\"" : "";
    }
}
