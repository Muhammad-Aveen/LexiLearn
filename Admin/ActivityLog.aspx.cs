using System;
using System.Data;

/// <summary>Admin: read the activity log (SELECT). Shows the newest 200 entries.</summary>
public partial class Admin_ActivityLog : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        DataTable t = AdminLog.GetRecent(200, txtSearch.Text);
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
        litCount.Text = t.Rows.Count == 0 ? "" : "Showing the newest " + t.Rows.Count + " entries";
    }

    protected void btnSearch_Click(object sender, EventArgs e) { BindList(); }
}
