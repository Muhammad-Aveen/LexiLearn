using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// Flashcard practice with spaced repetition. The browser runs the session (flip, rate); at the end it
/// sends the ratings to the server in one go. The server checks every card belongs to this member,
/// updates the boxes (UPDATE), gives XP and checks for badges.
/// </summary>
public partial class Member_Flashcards : System.Web.UI.Page
{
    private const int SessionSize = 20;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) LoadState(Request.QueryString["all"] == "1");
    }

    /// <summary>Decides what to show: nothing saved, all caught up, or a session of cards.</summary>
    private void LoadState(bool practiceAnyway)
    {
        int userId = AuthService.CurrentUserId;
        pnlEmpty.Visible = false;
        pnlCaughtUp.Visible = false;
        pnlSession.Visible = false;

        if (FlashcardRepository.CountSaved(userId) == 0)
        {
            pnlEmpty.Visible = true;
            return;
        }

        DataTable cards = practiceAnyway ? FlashcardRepository.GetRandom(userId, 15) : FlashcardRepository.GetDue(userId, SessionSize);
        if (cards.Rows.Count == 0)
        {
            DateTime? next = FlashcardRepository.GetNextReviewDate(userId);
            litNext.Text = next.HasValue
                ? "Your next card is due " + (next.Value.Date <= DateTime.Today.AddDays(1) ? "tomorrow" : "on " + next.Value.ToString("d MMM")) + ". Come back then, or practise early."
                : "Nothing is waiting right now.";
            pnlCaughtUp.Visible = true;
            return;
        }

        List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
        foreach (DataRow r in cards.Rows)
        {
            Dictionary<string, object> c = new Dictionary<string, object>();
            c["id"] = Convert.ToInt32(r["VocabID"]);
            c["w"] = Convert.ToString(r["Word"]);
            c["t"] = Convert.ToString(r["Translation"]);
            c["p"] = r["Pronunciation"] == DBNull.Value ? "" : Convert.ToString(r["Pronunciation"]);
            c["e"] = r["ExampleSentence"] == DBNull.Value ? "" : Convert.ToString(r["ExampleSentence"]);
            c["et"] = r["ExampleTranslation"] == DBNull.Value ? "" : Convert.ToString(r["ExampleTranslation"]);
            c["lang"] = Convert.ToString(r["LanguageCode"]);
            c["box"] = Convert.ToInt32(r["Box"]);
            list.Add(c);
        }

        litData.Text = JsonHelper.ScriptTag("fcData", list);
        pnlSession.Attributes["data-results"] = hfResults.ClientID;
        pnlSession.Attributes["data-btn"] = btnFinish.ClientID;
        pnlSession.Visible = true;
    }

    protected void btnFinish_Click(object sender, EventArgs e)
    {
        int userId = AuthService.CurrentUserId;
        string raw = hfResults.Value ?? "";
        hfResults.Value = "";

        string[] parts = raw.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        HashSet<int> seen = new HashSet<int>();
        int reviewed = 0, again = 0;

        for (int i = 0; i < parts.Length && i < 40; i++)
        {
            string[] pair = parts[i].Split(':');
            int vocabId;
            if (pair.Length != 2 || !int.TryParse(pair[0], out vocabId) || !seen.Add(vocabId)) continue;
            if (FlashcardRepository.ApplyReview(userId, vocabId, pair[1]))
            {
                reviewed++;
                if (pair[1] == "again") again++;
            }
        }

        if (reviewed > 0)
        {
            int xp = Math.Min(60, 5 + reviewed * 2);
            GamificationService.AwardActivity(userId, xp);
            List<string> badges = BadgeService.CheckAndAward(userId);

            string text = "Session complete! You reviewed " + reviewed + (reviewed == 1 ? " card" : " cards") +
                          (again > 0 ? " (" + again + " will come back soon)" : "") + ". +" + xp + " XP.";
            if (badges.Count > 0) text += " New badge: " + BadgeService.Describe(badges) + "!";
            litMsg.Text = Server.HtmlEncode(text);
            pnlMsg.Visible = true;
        }

        LoadState(false);
    }

    protected void btnAddAll_Click(object sender, EventArgs e)
    {
        int added = FlashcardRepository.AddAllFromMyCourses(AuthService.CurrentUserId);
        litMsg.Text = Server.HtmlEncode(added > 0
            ? "Added " + added + " words to your flashcards."
            : "You have not joined a course yet, so there are no words to add. Enrol in a course first.");
        pnlMsg.CssClass = added > 0 ? "alert alert-ok" : "alert alert-error";
        pnlMsg.Visible = true;
        LoadState(false);
    }
}
