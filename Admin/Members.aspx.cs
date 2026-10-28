using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: find members, suspend or re-activate them (UPDATE) and delete them (DELETE).</summary>
public partial class Admin_Members : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        DataTable t = AdminUserRepository.GetMembers(txtSearch.Text, ddlStatus.SelectedValue);
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
        litCount.Text = t.Rows.Count == 0 ? "" : t.Rows.Count + (t.Rows.Count == 1 ? " member" : " members") + (t.Rows.Count == 300 ? " (showing the first 300)" : "");
    }

    protected void btnSearch_Click(object sender, EventArgs e) { BindList(); }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        UserInfo target = UserRepository.GetById(id);
        if (target == null || target.Role != "Member")
        {
            Flash(pnlMsg, litMsg, "That member no longer exists.", false);
            BindList();
            return;
        }

        if (e.CommandName == "suspend")
        {
            AdminUserRepository.SetStatus(id, "Suspended");
            Log("Suspended member", "Member", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is suspended.", true);
        }
        else if (e.CommandName == "activate")
        {
            AdminUserRepository.SetStatus(id, "Active");
            Log("Activated member", "Member", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is active again.", true);
        }
        else if (e.CommandName == "delete")
        {
            if (AdminUserRepository.DeleteMember(id))
            {
                Log("Deleted member", "Member", id, target.Email);
                Flash(pnlMsg, litMsg, "Member deleted.", true);
            }
        }
        BindList();
    }

    protected string StatusText(object status)
    {
        string s = Convert.ToString(status);
        return s == "Pending" ? "Not verified" : s;
    }

    protected string StatusClass(object status)
    {
        string s = Convert.ToString(status);
        return s == "Active" ? "pill-ok" : (s == "Suspended" ? "pill-bad" : "pill-draft");
    }
}
