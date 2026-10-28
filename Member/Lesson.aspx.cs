using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// The lesson viewer. Only members enrolled in the course can open it.
/// Words can be saved (INSERT) or removed (DELETE); finishing the lesson saves progress (INSERT) and gives XP.
/// </summary>
public partial class Member_Lesson : System.Web.UI.Page
{
    private int lessonId;
    private int courseId;
    private DataRow lesson;
    private bool allowed;

    protected string LangCode = "en-US";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out lessonId)) { ShowNotFound(); return; }

        lesson = LessonRepository.GetLesson(lessonId);
        if (lesson == null) { ShowNotFound(); return; }

        courseId = Convert.ToInt32(lesson["CourseID"]);
        if (!CourseRepository.IsEnrolled(AuthService.CurrentUserId, courseId))
        {
            Response.Redirect("~/Public/CourseDetails.aspx?id=" + courseId + "&need=1");
            return;
        }

        allowed = true;
        LangCode = Convert.ToString(lesson["LanguageCode"]);

        if (IsPostBack) pnlXp.Visible = false;
        else Render();
    }

    /// <summary>Fills the whole page for the current lesson.</summary>
    private void Render()
    {
        int userId = AuthService.CurrentUserId;

        Page.Title = Convert.ToString(lesson["Title"]);
        litCrumbs.Text =
            "<a href=\"" + ResolveUrl("~/Public/CourseDetails.aspx?id=" + courseId) + "\">" + Server.HtmlEncode(Convert.ToString(lesson["CourseTitle"])) + "</a>" +
            " &rsaquo; Lesson " + Convert.ToInt32(lesson["Position"]) + " of " + Convert.ToInt32(lesson["LessonCount"]) +
            " &nbsp;<span class=\"lang-tag\">" + Server.HtmlEncode(Convert.ToString(lesson["NativeName"])) + "</span>";
        litTitle.Text = Server.HtmlEncode(Convert.ToString(lesson["Title"]));
        litVideo.Text = ContentHelper.YouTubeEmbed(lesson["VideoURL"] as string);
        litContent.Text = Convert.ToString(lesson["Content"]);   // written by admins (trusted HTML)

        BindVocab();

        bool done = LessonRepository.IsCompleted(userId, lessonId);
        pnlNotDone.Visible = !done;
        pnlDone.Visible = done;
        btnComplete.Visible = !done;

        int order = Convert.ToInt32(lesson["LessonOrder"]);
        int prev = LessonRepository.GetNeighbour(courseId, lessonId, order, -1);
        int next = LessonRepository.GetNeighbour(courseId, lessonId, order, +1);

        lnkPrev.Visible = prev != 0;
        if (prev != 0) lnkPrev.HRef = ResolveUrl("~/Member/Lesson.aspx?id=" + prev);

        if (next != 0)
        {
            lnkNext.HRef = ResolveUrl("~/Member/Lesson.aspx?id=" + next);
            lnkNext.InnerText = "Next lesson";
        }
        else
        {
            lnkNext.HRef = ResolveUrl("~/Public/CourseDetails.aspx?id=" + courseId);
            lnkNext.InnerText = "Back to the course";
        }

        pnlLesson.Visible = true;
        pnlNotFound.Visible = false;
    }

    private void BindVocab()
    {
        rptVocab.DataSource = LessonRepository.GetVocabulary(lessonId, AuthService.CurrentUserId);
        rptVocab.DataBind();
    }

    protected void rptVocab_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (!allowed || e.CommandName != "toggle") return;
        int vocabId;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out vocabId)) return;

        int userId = AuthService.CurrentUserId;
        if (LessonRepository.IsWordSaved(userId, vocabId)) LessonRepository.RemoveWord(userId, vocabId);
        else LessonRepository.SaveWord(userId, vocabId);
        BindVocab();
    }

    protected void btnComplete_Click(object sender, EventArgs e)
    {
        if (!allowed) return;
        int userId = AuthService.CurrentUserId;

        bool firstTime = LessonRepository.MarkComplete(userId, lessonId);
        Render();

        if (firstTime)
        {
            GamificationService.AwardActivity(userId, GamificationService.XpForLesson);
            StatsInfo stats = GamificationService.GetStats(userId);
            string message = "Lesson complete! +" + GamificationService.XpForLesson + " XP. Your streak is now " +
                             stats.CurrentStreak + (stats.CurrentStreak == 1 ? " day." : " days.");
            List<string> badges = BadgeService.CheckAndAward(userId);
            if (badges.Count > 0) message += " New badge: " + BadgeService.Describe(badges) + "!";
            litXp.Text = Server.HtmlEncode(message);
            pnlXp.Visible = true;
        }
    }

    private void ShowNotFound()
    {
        pnlNotFound.Visible = true;
        pnlLesson.Visible = false;
    }

    protected string SaveText(object isSaved) { return Convert.ToInt32(isSaved) == 1 ? "Saved (remove)" : "Save word"; }
    protected string SaveClass(object isSaved) { return Convert.ToInt32(isSaved) == 1 ? "btn btn-outline btn-sm btn-saved" : "btn btn-outline btn-sm"; }
}
