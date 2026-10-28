using System;
using System.Data;

/// <summary>A lesson anyone can try without an account. Only lessons marked "free sample" can be opened here.</summary>
public partial class Public_Sample : System.Web.UI.Page
{
    protected string LangCode = "en-US";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        int id;
        int.TryParse(Request.QueryString["id"], out id);

        DataRow lesson = LessonRepository.GetFreeSample(id);
        if (lesson == null)
        {
            pnlNone.Visible = true;
            return;
        }

        int lessonId = Convert.ToInt32(lesson["LessonID"]);
        LangCode = Convert.ToString(lesson["LanguageCode"]);

        Page.Title = Convert.ToString(lesson["Title"]) + " (free sample)";
        litCrumbs.Text = Server.HtmlEncode(Convert.ToString(lesson["NativeName"])) + " &middot; " +
                         Server.HtmlEncode(Convert.ToString(lesson["CourseTitle"]));
        litTitle.Text = Server.HtmlEncode(Convert.ToString(lesson["Title"]));
        litVideo.Text = ContentHelper.YouTubeEmbed(lesson["VideoURL"] as string);
        litContent.Text = Convert.ToString(lesson["Content"]);   // written by admins (trusted HTML)

        rptVocab.DataSource = LessonRepository.GetVocabulary(lessonId, 0);
        rptVocab.DataBind();

        rptOthers.DataSource = LessonRepository.GetFreeSamples();
        rptOthers.DataBind();

        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        phStripGuest.Visible = !signedIn;
        phStripMember.Visible = signedIn;
        if (signedIn)
        {
            lnkStripDash.HRef = AuthService.HomeUrl(AuthService.CurrentRole);
            litNote.Text = "Press Listen to hear each word. Enrol in the full course to save words and practise them as flashcards.";
            litStrip.Text = "Want the whole course? Find it below.";
        }
        else
        {
            litNote.Text = "Press Listen to hear each word. Create a free account to save words and practise them as flashcards.";
            litStrip.Text = "Enjoyed this lesson? Keep going for free.";
        }

        pnlLesson.Visible = true;
    }
}
