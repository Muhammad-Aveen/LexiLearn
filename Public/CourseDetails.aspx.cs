using System;
using System.Data;
using System.Web;

/// <summary>
/// One course: description, lessons, and the Enrol / Leave buttons.
/// Guests can read everything; enrolling asks them to log in first.
/// (INSERT on enrol, DELETE on leave.)
/// </summary>
public partial class Public_CourseDetails : System.Web.UI.Page
{
    private int courseId;
    private bool signedIn;
    private bool enrolled;

    protected void Page_Load(object sender, EventArgs e)
    {
        signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        if (!int.TryParse(Request.QueryString["id"], out courseId)) { ShowNotFound(); return; }
        LoadPage();
    }

    private void LoadPage()
    {
        DataRow course = CourseRepository.GetCourse(courseId);
        if (course == null) { ShowNotFound(); return; }

        int userId = signedIn ? AuthService.CurrentUserId : 0;
        enrolled = signedIn && CourseRepository.IsEnrolled(userId, courseId);

        Page.Title = Convert.ToString(course["Title"]);
        litLangCrumb.Text = Server.HtmlEncode(Convert.ToString(course["LanguageName"]));
        litTitle.Text = Server.HtmlEncode(Convert.ToString(course["Title"]));
        litDescription.Text = Server.HtmlEncode(Convert.ToString(course["Description"]));
        litLevel.Text = "Level " + Server.HtmlEncode(Convert.ToString(course["Level"]));
        litLessons.Text = Convert.ToString(course["LessonCount"]) + " lessons";
        litWords.Text = Convert.ToString(course["WordCount"]) + " words";
        litLearners.Text = Convert.ToString(course["LearnerCount"]) + " learners";

        DataTable lessons = CourseRepository.GetLessons(courseId, userId);
        rptLessons.DataSource = lessons;
        rptLessons.DataBind();

        pnlJoin.Visible = !enrolled;
        pnlGuestNote.Visible = !signedIn;
        pnlEnrolled.Visible = enrolled;

        if (enrolled)
        {
            int done = 0, first = 0, next = 0;
            foreach (DataRow r in lessons.Rows)
            {
                int id = Convert.ToInt32(r["LessonID"]);
                if (first == 0) first = id;
                if (Convert.ToInt32(r["IsDone"]) == 1) done++;
                else if (next == 0) next = id;
            }
            litProgress.Text = "You have finished " + done + " of " + lessons.Rows.Count + " lessons.";
            int target = next != 0 ? next : first;
            lnkContinue.HRef = target == 0 ? ResolveUrl("~/Member/MyCourses.aspx") : ResolveUrl("~/Member/Lesson.aspx?id=" + target);
            lnkContinue.InnerText = done == 0 ? "Start the first lesson" : (next == 0 ? "Review the course" : "Continue learning");
        }

        // Messages after enrolling / leaving
        if (Request.QueryString["joined"] == "1") ShowMessage("You are enrolled! Start with the first lesson below.");
        else if (Request.QueryString["left"] == "1") ShowMessage("You left this course. Your progress is saved if you join again.");
        else if (Request.QueryString["need"] == "1") ShowMessage("Enrol in this course to open its lessons.");

        pnlCourse.Visible = true;
        pnlNotFound.Visible = false;
    }

    protected void btnEnroll_Click(object sender, EventArgs e)
    {
        if (!signedIn)
        {
            Response.Redirect("~/Account/Login.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
            return;
        }
        CourseRepository.Enroll(AuthService.CurrentUserId, courseId);
        Response.Redirect("~/Public/CourseDetails.aspx?id=" + courseId + "&joined=1");
    }

    protected void btnUnenroll_Click(object sender, EventArgs e)
    {
        if (!signedIn) return;
        CourseRepository.Unenroll(AuthService.CurrentUserId, courseId);
        Response.Redirect("~/Public/CourseDetails.aspx?id=" + courseId + "&left=1");
    }

    private void ShowNotFound()
    {
        Response.TrySkipIisCustomErrors = true;
        Response.StatusCode = 404;
        pnlNotFound.Visible = true;
        pnlCourse.Visible = false;
    }

    private void ShowMessage(string text)
    {
        litMsg.Text = Server.HtmlEncode(text);
        pnlMsg.Visible = true;
    }

    // ---- helpers used by the lesson list in the markup ----
    protected string RowClass(object item)
    {
        DataRowView r = (DataRowView)item;
        return (enrolled && Convert.ToInt32(r["IsDone"]) == 1) ? "done" : "";
    }

    protected string FreeTag(object item)
    {
        DataRowView r = (DataRowView)item;
        return Convert.ToBoolean(r["IsFreeSample"]) ? " &middot; free sample" : "";
    }

    protected string LessonLink(object item)
    {
        DataRowView r = (DataRowView)item;
        int id = Convert.ToInt32(r["LessonID"]);
        if (enrolled)
        {
            bool done = Convert.ToInt32(r["IsDone"]) == 1;
            return "<a class=\"go\" href=\"" + ResolveUrl("~/Member/Lesson.aspx?id=" + id) + "\">" + (done ? "Review" : "Start") + "</a>";
        }
        if (Convert.ToBoolean(r["IsFreeSample"]))
            return "<a class=\"go\" href=\"" + ResolveUrl("~/Public/Sample.aspx?id=" + id) + "\">Try it free</a>";
        return "<span class=\"lock\">Enrol to unlock</span>";
    }
}
