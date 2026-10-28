using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: manage languages. INSERT, SELECT, UPDATE and DELETE on the Languages table.</summary>
public partial class Admin_Languages : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindList();
    }

    private void BindList()
    {
        rpt.DataSource = ContentAdminRepository.GetLanguages();
        rpt.DataBind();
    }

    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        txtName.Text = txtNative.Text = txtCode.Text = txtDesc.Text = "";
        chkActive.Checked = true;
        litFormTitle.Text = "Add a language";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetLanguage(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That language no longer exists.", false); BindList(); return; }
            txtName.Text = Convert.ToString(r["LanguageName"]);
            txtNative.Text = Convert.ToString(r["NativeName"]);
            txtCode.Text = Convert.ToString(r["LanguageCode"]);
            txtDesc.Text = r["Description"] == DBNull.Value ? "" : Convert.ToString(r["Description"]);
            chkActive.Checked = Convert.ToBoolean(r["IsActive"]);
            litFormTitle.Text = "Edit " + txtName.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") ShowForm(id);
        else if (e.CommandName == "delete")
        {
            DataRow r = ContentAdminRepository.GetLanguage(id);
            string error = ContentAdminRepository.DeleteLanguage(id);
            if (error != null) Flash(pnlMsg, litMsg, error, false);
            else
            {
                Log("Deleted language", "Language", id, r == null ? "" : Convert.ToString(r["LanguageName"]));
                Flash(pnlMsg, litMsg, "Language deleted.", true);
            }
            BindList();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        string desc = txtDesc.Text.Trim();
        if (desc.Length > 500) desc = desc.Substring(0, 500);

        string error = ContentAdminRepository.SaveLanguage(id, txtName.Text.Trim(), txtNative.Text.Trim(), txtCode.Text.Trim(), desc, chkActive.Checked, out savedId);
        if (error != null) { Flash(pnlMsg, litMsg, error, false); return; }

        Log(id == 0 ? "Added language" : "Edited language", "Language", savedId, txtName.Text.Trim());
        Flash(pnlMsg, litMsg, "Language saved.", true);
        pnlForm.Visible = false;
        BindList();
    }
}
