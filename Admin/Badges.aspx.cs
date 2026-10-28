using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: manage badges (INSERT, SELECT, UPDATE, DELETE). The goal is stored as a rule such as "STREAK:7".</summary>
public partial class Admin_Badges : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        rpt.DataSource = ContentAdminRepository.GetBadges();
        rpt.DataBind();
    }

    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        txtName.Text = txtDesc.Text = "";
        txtAmount.Text = "1";
        ddlIcon.SelectedValue = "mint";
        ddlMetric.SelectedValue = "LESSONS";
        litFormTitle.Text = "Add a badge";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetBadge(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That badge no longer exists.", false); BindList(); return; }
            txtName.Text = Convert.ToString(r["Name"]);
            txtDesc.Text = Convert.ToString(r["Description"]);
            if (ddlIcon.Items.FindByValue(Convert.ToString(r["IconKey"])) != null) ddlIcon.SelectedValue = Convert.ToString(r["IconKey"]);
            string[] rule = Convert.ToString(r["Criteria"]).Split(':');
            if (rule.Length == 2)
            {
                if (ddlMetric.Items.FindByValue(rule[0]) != null) ddlMetric.SelectedValue = rule[0];
                txtAmount.Text = rule[1];
            }
            litFormTitle.Text = "Edit " + txtName.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") { ShowForm(id); return; }
        if (e.CommandName == "delete")
        {
            DataRow r = ContentAdminRepository.GetBadge(id);
            ContentAdminRepository.DeleteBadge(id);
            Log("Deleted badge", "Badge", id, r == null ? "" : Convert.ToString(r["Name"]));
            Flash(pnlMsg, litMsg, "Badge deleted.", true);
            BindList();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        string criteria = ddlMetric.SelectedValue + ":" + ToInt(txtAmount.Text);

        string error = ContentAdminRepository.SaveBadge(id, txtName.Text.Trim(), txtDesc.Text.Trim(), ddlIcon.SelectedValue, criteria, out savedId);
        if (error != null) { Flash(pnlMsg, litMsg, error, false); return; }

        Log(id == 0 ? "Added badge" : "Edited badge", "Badge", savedId, txtName.Text.Trim());
        Flash(pnlMsg, litMsg, "Badge saved.", true);
        pnlForm.Visible = false;
        BindList();
    }
}
