using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

/// <summary>Admin: manage lessons (INSERT, SELECT, UPDATE, DELETE), publish them and mark free samples.</summary>
public partial class Admin_Lessons : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        DataTable courses = ContentAdminRepository.GetCourseOptions();
        ddlFilter.DataSource = courses;
        ddlFilter.DataTextField = "Title";
        ddlFilter.DataValueField = "CourseID";
        ddlFilter.DataBind();
        ddlFilter.Items.Insert(0, new ListItem("All courses", "0"));

        ddlCourse.DataSource = courses;
        ddlCourse.DataTextField = "Title";
        ddlCourse.DataValueField = "CourseID";
        ddlCourse.DataBind();
        ddlCourse.Items.Insert(0, new ListItem("Choose a course", "0"));

        BindList();
        if (Request.QueryString["new"] == "1") ShowForm(0);
    }

    private void BindList()
    {
        DataTable t = ContentAdminRepository.GetLessons(ToInt(ddlFilter.SelectedValue));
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
        txtTitle.Text = txtContent.Text = txtVideo.Text = "";
        txtOrder.Text = "1";
        ddlCourse.SelectedValue = ddlFilter.SelectedValue;
        chkFree.Checked = false;
        chkPublished.Checked = false;
        litFormTitle.Text = "Add a lesson";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetLesson(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That lesson no longer exists.", false); BindList(); return; }
            txtTitle.Text = Convert.ToString(r["Title"]);
            txtContent.Text = r["Content"] == DBNull.Value ? "" : Convert.ToString(r["Content"]);
            txtVideo.Text = r["VideoURL"] == DBNull.Value ? "" : Convert.ToString(r["VideoURL"]);
            txtOrder.Text = Convert.ToString(r["LessonOrder"]);
            ddlCourse.SelectedValue = Convert.ToString(r["CourseID"]);
            chkFree.Checked = Convert.ToBoolean(r["IsFreeSample"]);
            chkPublished.Checked = Convert.ToBoolean(r["IsPublished"]);
            hfStamp.Value = (r["LastModifiedDate"] == DBNull.Value ? 0 : Convert.ToDateTime(r["LastModifiedDate"]).Ticks).ToString();
            litFormTitle.Text = "Edit " + txtTitle.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") { ShowForm(id); return; }

        DataRow lesson = ContentAdminRepository.GetLesson(id);
        if (lesson == null) { Flash(pnlMsg, litMsg, "That lesson no longer exists.", false); BindList(); return; }
        string title = Convert.ToString(lesson["Title"]);

        if (e.CommandName == "toggle")
        {
            bool publish = !Convert.ToBoolean(lesson["IsPublished"]);
            ContentAdminRepository.SetLessonPublished(id, publish, Me.UserID);
            Log(publish ? "Published lesson" : "Unpublished lesson", "Lesson", id, title);
            Flash(pnlMsg, litMsg, "\"" + title + "\" is now " + (publish ? "published." : "a draft."), true);
        }
        else if (e.CommandName == "delete")
        {
            ContentAdminRepository.DeleteLesson(id);
            Log("Deleted lesson", "Lesson", id, title);
            Flash(pnlMsg, litMsg, "Lesson deleted.", true);
        }
        BindList();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        int courseId = ToInt(ddlCourse.SelectedValue);
        if (courseId == 0) { Flash(pnlMsg, litMsg, "Choose a course.", false); return; }

        string video = txtVideo.Text.Trim();
        if (video.Length > 0 && ContentHelper.YouTubeEmbed(video).Length == 0)
        {
            Flash(pnlMsg, litMsg, "The video must be a YouTube link, like https://www.youtube.com/watch?v=abc12345678", false);
            return;
        }

        string content = ContentHelper.SanitizeHtml(txtContent.Text.Trim());
        string error = ContentAdminRepository.SaveLesson(id, courseId, txtTitle.Text.Trim(), content, video.Length == 0 ? null : video,
            ToInt(txtOrder.Text), chkFree.Checked, chkPublished.Checked, Me.UserID, ToLong(hfStamp.Value), out savedId);
        if (error == ContentAdminRepository.Conflict) { Flash(pnlMsg, litMsg, ConflictText, false); return; }
        if (error != null) { Flash(pnlMsg, litMsg, error, false); return; }

        Log(id == 0 ? "Added lesson" : "Edited lesson", "Lesson", savedId, txtTitle.Text.Trim());
        Flash(pnlMsg, litMsg, "Lesson saved.", true);
        pnlForm.Visible = false;
        BindList();
    }

    protected string EditedBy(object name, object when)
    {
        if (name == DBNull.Value || name == null) return "<small>Not edited yet</small>";
        return HttpUtility.HtmlEncode(Convert.ToString(name)) + "<small>" + ContentHelper.TimeAgo(when) + "</small>";
    }
}
