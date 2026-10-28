using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: moderate the forum. Reports can be closed by hiding the content (UPDATE), deleting it (DELETE) or dismissing the report.</summary>
public partial class Admin_Forum : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindAll();
    }

    private void BindAll()
    {
        DataTable reports = ForumRepository.GetOpenReports();
        rptReports.DataSource = reports;
        rptReports.DataBind();
        pnlNoReports.Visible = reports.Rows.Count == 0;

        DataTable posts = ForumRepository.GetRecentPosts(40);
        rptPosts.DataSource = posts;
        rptPosts.DataBind();
        pnlNoPosts.Visible = posts.Rows.Count == 0;
    }

    protected void rptReports_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] parts = Convert.ToString(e.CommandArgument).Split('|');
        if (parts.Length != 3) return;
        int reportId = ToInt(parts[0]), targetId = ToInt(parts[2]);
        string type = parts[1] == "Reply" ? "Reply" : "Post";

        if (e.CommandName == "hide")
        {
            ForumRepository.SetHidden(type, targetId, true);
            ForumRepository.CloseReports(type, targetId, "Resolved", Me.UserID);
            Log("Hid forum " + type.ToLower(), "Forum" + type, targetId, "After a report");
            Flash(pnlMsg, litMsg, "The " + type.ToLower() + " is hidden and the report is closed.", true);
        }
        else if (e.CommandName == "delete")
        {
            ForumRepository.CloseReports(type, targetId, "Resolved", Me.UserID);
            ForumRepository.DeleteContent(type, targetId);
            Log("Deleted forum " + type.ToLower(), "Forum" + type, targetId, "After a report");
            Flash(pnlMsg, litMsg, "The " + type.ToLower() + " was deleted.", true);
        }
        else if (e.CommandName == "dismiss")
        {
            ForumRepository.DismissReport(reportId, Me.UserID);
            Log("Dismissed report", "ForumReport", reportId, type + " " + targetId);
            Flash(pnlMsg, litMsg, "Report dismissed.", true);
        }
        BindAll();
    }

    protected void rptPosts_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        DataRow post = ForumRepository.GetPost(id);
        if (post == null) { BindAll(); return; }
        string title = Convert.ToString(post["Title"]);

        if (e.CommandName == "toggle")
        {
            bool hide = !Convert.ToBoolean(post["IsHidden"]);
            ForumRepository.SetHidden("Post", id, hide);
            Log(hide ? "Hid forum post" : "Showed forum post", "ForumPost", id, title);
            Flash(pnlMsg, litMsg, "Post is now " + (hide ? "hidden." : "visible."), true);
        }
        else if (e.CommandName == "delete")
        {
            ForumRepository.CloseReports("Post", id, "Resolved", Me.UserID);
            ForumRepository.DeleteContent("Post", id);
            Log("Deleted forum post", "ForumPost", id, title);
            Flash(pnlMsg, litMsg, "Post deleted.", true);
        }
        BindAll();
    }
}
