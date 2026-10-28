using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>The member's (or admin's) notifications: SELECT, mark as read (UPDATE) and delete (DELETE).</summary>
public partial class Account_Notifications : System.Web.UI.Page
{
    private DataTable current;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        current = NotificationRepository.GetForUser(AuthService.CurrentUserId, 100);
        rpt.DataSource = current;
        rpt.DataBind();
        pnlEmpty.Visible = current.Rows.Count == 0;
    }

    protected void btnReadAll_Click(object sender, EventArgs e) { NotificationRepository.MarkAllRead(AuthService.CurrentUserId); BindList(); }
    protected void btnClear_Click(object sender, EventArgs e) { NotificationRepository.DeleteAll(AuthService.CurrentUserId); BindList(); }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int userId = AuthService.CurrentUserId;
        int id;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

        if (e.CommandName == "delete")
        {
            NotificationRepository.Delete(userId, id);
        }
        else if (e.CommandName == "open")
        {
            NotificationRepository.MarkRead(userId, id);
            DataTable all = NotificationRepository.GetForUser(userId, 100);
            foreach (DataRow r in all.Rows)
            {
                if (Convert.ToInt32(r["NotificationID"]) == id)
                {
                    string link = Convert.ToString(r["LinkURL"]);
                    if (link.StartsWith("~/")) { Response.Redirect(link); return; }
                }
            }
        }
        BindList();
    }

    /// <summary>Only links inside our own site (starting with ~/) get an Open button.</summary>
    protected bool HasLink(object link)
    {
        return link != null && link != DBNull.Value && Convert.ToString(link).StartsWith("~/");
    }
}
