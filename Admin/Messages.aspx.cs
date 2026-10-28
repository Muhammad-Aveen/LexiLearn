using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: the contact inbox. Read, mark read/unread (UPDATE) and delete (DELETE) messages.</summary>
public partial class Admin_Messages : AdminPage
{
    private bool UnreadOnly
    {
        get { return ViewState["UnreadOnly"] != null && (bool)ViewState["UnreadOnly"]; }
        set { ViewState["UnreadOnly"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        DataTable t = ContactRepository.GetAll(UnreadOnly);
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
        lnkAll.CssClass = UnreadOnly ? "tab" : "tab active";
        lnkUnread.CssClass = UnreadOnly ? "tab active" : "tab";
    }

    protected void lnkAll_Click(object sender, EventArgs e) { UnreadOnly = false; BindList(); }
    protected void lnkUnread_Click(object sender, EventArgs e) { UnreadOnly = true; BindList(); }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "toggle")
        {
            DataRow current = null;
            foreach (DataRow r in ContactRepository.GetAll(false).Rows) { if (Convert.ToInt32(r["MessageID"]) == id) { current = r; break; } }
            if (current != null) ContactRepository.SetRead(id, !Convert.ToBoolean(current["IsRead"]));
        }
        else if (e.CommandName == "delete")
        {
            ContactRepository.Delete(id);
            Log("Deleted contact message", "Message", id, "");
            Flash(pnlMsg, litMsg, "Message deleted.", true);
        }
        BindList();
    }
}
