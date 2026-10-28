using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: manage quizzes (INSERT, SELECT, UPDATE, DELETE). Questions are managed on the next page.</summary>
public partial class Admin_Quizzes : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        ddlCourse.DataSource = ContentAdminRepository.GetCourseOptions();
        ddlCourse.DataTextField = "Title";
        ddlCourse.DataValueField = "CourseID";
        ddlCourse.DataBind();
        ddlCourse.Items.Insert(0, new ListItem("Choose a course", "0"));

        BindList();
        if (Request.QueryString["new"] == "1") ShowForm(0);
    }

    private void BindList()
    {
        DataTable t = ContentAdminRepository.GetQuizzes();
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
    }

    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        txtTitle.Text = "";
        txtTime.Text = "0";
        txtPass.Text = "60";
        ddlCourse.SelectedValue = "0";
        chkPublished.Checked = false;
        litFormTitle.Text = "New quiz";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetQuizRow(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That quiz no longer exists.", false); BindList(); return; }
            txtTitle.Text = Convert.ToString(r["Title"]);
            txtTime.Text = Convert.ToString(r["TimeLimit"]);
            txtPass.Text = Convert.ToString(r["PassMark"]);
            ddlCourse.SelectedValue = Convert.ToString(r["CourseID"]);
            chkPublished.Checked = Convert.ToBoolean(r["IsPublished"]);
            litFormTitle.Text = "Edit " + txtTitle.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") { ShowForm(id); return; }

        DataRow quiz = ContentAdminRepository.GetQuizRow(id);
        if (quiz == null) { Flash(pnlMsg, litMsg, "That quiz no longer exists.", false); BindList(); return; }
        string title = Convert.ToString(quiz["Title"]);

        if (e.CommandName == "toggle")
        {
            bool publish = !Convert.ToBoolean(quiz["IsPublished"]);
            ContentAdminRepository.SetQuizPublished(id, publish);
            Log(publish ? "Published quiz" : "Unpublished quiz", "Quiz", id, title);
            Flash(pnlMsg, litMsg, "\"" + title + "\" is now " + (publish ? "published." : "a draft."), true);
        }
        else if (e.CommandName == "delete")
        {
            ContentAdminRepository.DeleteQuiz(id);
            Log("Deleted quiz", "Quiz", id, title);
            Flash(pnlMsg, litMsg, "Quiz deleted.", true);
        }
        BindList();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        int courseId = ToInt(ddlCourse.SelectedValue);
        if (courseId == 0) { Flash(pnlMsg, litMsg, "Choose a course.", false); return; }

        ContentAdminRepository.SaveQuiz(id, courseId, txtTitle.Text.Trim(), ToInt(txtTime.Text), ToInt(txtPass.Text), chkPublished.Checked, out savedId);
        Log(id == 0 ? "Added quiz" : "Edited quiz", "Quiz", savedId, txtTitle.Text.Trim());
        Flash(pnlMsg, litMsg, id == 0 ? "Quiz created. Use the Questions button to add questions." : "Quiz saved.", true);
        pnlForm.Visible = false;
        BindList();
    }
}
