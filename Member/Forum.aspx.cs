using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Course forum: list posts (SELECT) and start a new one (INSERT). Members can only use the forums of courses they joined.</summary>
public partial class Member_Forum : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        DataTable mine = CourseRepository.GetMyCourses(AuthService.CurrentUserId);
        if (mine.Rows.Count == 0) { pnlNoCourse.Visible = true; pnlMain.Visible = false; return; }

        ddlCourse.DataSource = mine;
        ddlCourse.DataTextField = "Title";
        ddlCourse.DataValueField = "CourseID";
        ddlCourse.DataBind();

        int requested;
        if (int.TryParse(Request.QueryString["course"], out requested) && ddlCourse.Items.FindByValue(requested.ToString()) != null)
            ddlCourse.SelectedValue = requested.ToString();

        BindPosts();
    }

    private int SelectedCourse
    {
        get
        {
            int id;
            return int.TryParse(ddlCourse.SelectedValue, out id) ? id : 0;
        }
    }

    private bool IsEnrolled(int courseId)
    {
        return courseId > 0 && CourseRepository.IsEnrolled(AuthService.CurrentUserId, courseId);
    }

    private void BindPosts()
    {
        DataTable posts = ForumRepository.GetPosts(SelectedCourse, 50);
        rpt.DataSource = posts;
        rpt.DataBind();
        pnlEmpty.Visible = posts.Rows.Count == 0;
    }

    protected void ddlCourse_Changed(object sender, EventArgs e) { pnlForm.Visible = false; pnlMsg.Visible = false; BindPosts(); }
    protected void btnNew_Click(object sender, EventArgs e) { txtTitle.Text = txtBody.Text = ""; pnlForm.Visible = true; }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    protected void btnPost_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int courseId = SelectedCourse;
        if (!IsEnrolled(courseId)) { Show("Join the course to post in its forum.", false); return; }

        string title = txtTitle.Text.Trim();
        string body = txtBody.Text.Trim();
        if (title.Length < 5 || title.Length > 200 || body.Length < 10 || body.Length > 4000) { Show("Check the length of your title and message.", false); return; }

        int id = ForumRepository.AddPost(AuthService.CurrentUserId, courseId, title, body);
        Response.Redirect("~/Member/ForumThread.aspx?id=" + id);
    }

    private void Show(string text, bool ok)
    {
        pnlMsg.CssClass = ok ? "alert alert-ok" : "alert alert-error";
        litMsg.Text = Server.HtmlEncode(text);
        pnlMsg.Visible = true;
    }
}
