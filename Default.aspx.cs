using System;
using System.Data;

/// <summary>Home page. SELECTs the active languages from the database and shows them.</summary>
public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        phHeroGuest.Visible = !signedIn;
        phHeroMember.Visible = signedIn;
        if (signedIn)
        {
            string home = AuthService.HomeUrl(AuthService.CurrentRole);
            lnkHeroDash.HRef = home;
            lnkDemo.HRef = AuthService.IsAdmin ? home : "~/Member/Flashcards.aspx";
            lnkDemo.InnerText = AuthService.IsAdmin ? "Open admin area" : "Practise now";
            lnkBand.HRef = home;
            lnkBand.InnerText = AuthService.IsAdmin ? "Open admin area" : "Continue learning";
            litBandTitle.Text = "Ready for today's lesson?";
        }
        else
        {
            litBandTitle.Text = "Your first lesson takes five minutes.";
        }

        // The flashcard preview: a clearly labelled sample for visitors, the member's own numbers when signed in
        if (signedIn && !AuthService.IsAdmin)
        {
            StatsInfo stats = GamificationService.GetStats(AuthService.CurrentUserId);
            litDemoPill.Text = stats.CurrentStreak > 0 ? stats.CurrentStreak + "-day streak" : "Start your streak today";
            litDemoXp.Text = "Your level: " + stats.Level + " &middot; " + stats.TotalXP.ToString("N0") + " XP";
            demoBar.Style["width"] = stats.LevelPercent + "%";
            phDemoBar.Visible = true;
        }
        else
        {
            litDemoPill.Text = "Free preview";
            litDemoXp.Text = "Tap Show answer, then Listen. Create a free account to save words and earn XP.";
        }

        if (!IsPostBack)
        {
            DataTable languages = LanguageRepository.GetActive();
            rptChips.DataSource = languages;
            rptChips.DataBind();
            rptLanguages.DataSource = languages;
            rptLanguages.DataBind();
        }
    }

    /// <summary>Visitors are sent to register; signed-in members go straight to that language's courses.</summary>
    protected string LanguageLink(object languageId)
    {
        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        return signedIn
            ? ResolveUrl("~/Public/Courses.aspx?lang=" + languageId)
            : ResolveUrl("~/Account/Register.aspx?lang=" + languageId);
    }

    protected string LanguageLinkText(object languageName)
    {
        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        string name = Server.HtmlEncode(Convert.ToString(languageName));
        return signedIn ? "See " + name + " courses" : "Learn " + name;
    }
}
