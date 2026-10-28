using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>
/// Admin: manage courses (INSERT, SELECT, UPDATE, DELETE) and publish / unpublish them.
/// If two admins edit the same course, the second save is refused with a warning instead of overwriting the first.
/// </summary>
public partial class Admin_Courses : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        ddlFilter.DataSource = LanguageRepository.GetActive();
        ddlFilter.DataTextField = "LanguageName";
        ddlFilter.DataValueField = "LanguageID";
        ddlFilter.DataBind();
        ddlFilter.Items.Insert(0, new ListItem("All languages", "0"));

        ddlLanguage.DataSource = ContentAdminRepository.GetLanguages();
        ddlLanguage.DataTextField = "LanguageName";
        ddlLanguage.DataValueField = "LanguageID";
        ddlLanguage.DataBind();
        ddlLanguage.Items.Insert(0, new ListItem("Choose a language", "0"));

        BindList();
        if (Request.QueryString["new"] == "1") ShowForm(0);
    }

    private void BindList()
    {
        DataTable t = ContentAdminRepository.GetCourses(ToInt(ddlFilter.SelectedValue));
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
    }

    protected void ddlFilter_Changed(object sender, EventArgs e) { pnlForm.Visible = false; BindList(); }
    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        hfStamp.Value = "0";
        txtTitle.Text = txtDesc.Text = "";
        ddlLanguage.SelectedValue = ddlFilter.SelectedValue;
        ddlLevel.SelectedValue = "A1";
        chkPublished.Checked = false;
        litFormTitle.Text = "Add a course";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetCourse(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That course no longer exists.", false); BindList(); return; }
            txtTitle.Text = Convert.ToString(r["Title"]);
            txtDesc.Text = r["Description"] == DBNull.Value ? "" : Convert.ToString(r["Description"]);
            ddlLanguage.SelectedValue = Convert.ToString(r["LanguageID"]);
            ddlLevel.SelectedValue = Convert.ToString(r["Level"]);
            chkPublished.Checked = Convert.ToBoolean(r["IsPublished"]);
            hfStamp.Value = (r["LastModifiedDate"] == DBNull.Value ? 0 : Convert.ToDateTime(r["LastModifiedDate"]).Ticks).ToString();
            litFormTitle.Text = "Edit " + txtTitle.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        DataRow course = ContentAdminRepository.GetCourse(id);
        string title = course == null ? "" : Convert.ToString(course["Title"]);

        if (e.CommandName == "edit") { ShowForm(id); return; }
        if (course == null) { Flash(pnlMsg, litMsg, "That course no longer exists.", false); BindList(); return; }

        if (e.CommandName == "toggle")
        {
            bool publish = !Convert.ToBoolean(course["IsPublished"]);
            ContentAdminRepository.SetCoursePublished(id, publish, Me.UserID);
            Log(publish ? "Published course" : "Unpublished course", "Course", id, title);
            Flash(pnlMsg, litMsg, "\"" + title + "\" is now " + (publish ? "published." : "a draft."), true);
        }
        else if (e.CommandName == "delete")
        {
            ContentAdminRepository.DeleteCourse(id);
            Log("Deleted course", "Course", id, title);
            Flash(pnlMsg, litMsg, "Course deleted.", true);
        }
        BindList();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        int languageId = ToInt(ddlLanguage.SelectedValue);
        if (languageId == 0) { Flash(pnlMsg, litMsg, "Choose a language.", false); return; }

        string desc = txtDesc.Text.Trim();
        if (desc.Length > 1000) desc = desc.Substring(0, 1000);

        string error = ContentAdminRepository.SaveCourse(id, languageId, txtTitle.Text.Trim(), desc, ddlLevel.SelectedValue, chkPublished.Checked, Me.UserID, ToLong(hfStamp.Value), out savedId);
        if (error == ContentAdminRepository.Conflict) { Flash(pnlMsg, litMsg, ConflictText, false); return; }
        if (error != null) { Flash(pnlMsg, litMsg, error, false); return; }

        Log(id == 0 ? "Added course" : "Edited course", "Course", savedId, txtTitle.Text.Trim());
        Flash(pnlMsg, litMsg, "Course saved.", true);
        pnlForm.Visible = false;
        BindList();
    }

    protected string EditedBy(object name, object when)
    {
        if (name == DBNull.Value || name == null) return "<small>Not edited yet</small>";
        return HttpUtility.HtmlEncode(Convert.ToString(name)) + "<small>" + ContentHelper.TimeAgo(when) + "</small>";
    }
}
