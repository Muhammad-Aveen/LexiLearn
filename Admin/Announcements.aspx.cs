using System;
using System.Data;

/// <summary>Admin: send a notification to every active member (INSERT one notification per member).</summary>
public partial class Admin_Announcements : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindRecent();
    }

    private void BindRecent()
    {
        DataTable t = AdminLog.GetRecent(10, "Sent announcement");
        rpt.DataSource = t;
        rpt.DataBind();
        pnlNone.Visible = t.Rows.Count == 0;
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string title = txtTitle.Text.Trim();
        string message = txtMessage.Text.Trim();
        if (title.Length == 0 || message.Length < 3 || message.Length > 500) { Flash(pnlMsg, litMsg, "Write a title and a message of 3 to 500 characters.", false); return; }

        int sent = NotificationRepository.SendToAllMembers(title, message, null);
        Log("Sent announcement", "Announcement", null, title + " (" + sent + " members)");
        Flash(pnlMsg, litMsg, "Announcement sent to " + sent + (sent == 1 ? " member." : " members."), true);
        txtTitle.Text = "";
        txtMessage.Text = "";
        BindRecent();
    }
}
