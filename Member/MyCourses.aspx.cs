using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>The member's enrolled courses with progress. "Leave" removes the enrolment (DELETE).</summary>
public partial class Member_MyCourses : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindCourses();
    }

    private void BindCourses()
    {
        DataTable t = CourseRepository.GetMyCourses(AuthService.CurrentUserId);
        rptCourses.DataSource = t;
        rptCourses.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
    }

    protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName != "leave") return;
        int courseId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out courseId)) return;

        CourseRepository.Unenroll(AuthService.CurrentUserId, courseId);
        litMsg.Text = Server.HtmlEncode("You left the course. Your progress is saved if you join again.");
        pnlMsg.Visible = true;
        BindCourses();
    }

    protected string ContinueUrl(object item)
    {
        DataRowView r = (DataRowView)item;
        object target = r["NextLessonID"] != DBNull.Value ? r["NextLessonID"] : r["FirstLessonID"];
        if (target == DBNull.Value) return ResolveUrl("~/Public/CourseDetails.aspx?id=" + Convert.ToInt32(r["CourseID"]));
        return ResolveUrl("~/Member/Lesson.aspx?id=" + Convert.ToInt32(target));
    }

    protected string ContinueText(object item)
    {
        DataRowView r = (DataRowView)item;
        int done = Convert.ToInt32(r["DoneLessons"]);
        int total = Convert.ToInt32(r["TotalLessons"]);
        if (total > 0 && done >= total) return "Review";
        return done == 0 ? "Start" : "Continue";
    }
}
