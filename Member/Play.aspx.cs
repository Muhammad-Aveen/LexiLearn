using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// One page runs all five games (match, sentence, listening, speed, daily). It sends the words to the browser,
/// the browser runs the game, and the final score comes back here: the server clamps it, works out the XP
/// itself, saves the result (INSERT) and checks for badges.
/// </summary>
public partial class Member_Play : System.Web.UI.Page
{
    private string game;
    private int courseId;

    protected void Page_Load(object sender, EventArgs e)
    {
        game = (Request.QueryString["game"] ?? "").ToLowerInvariant();
        if (!GameRules.IsValidGame(game)) { ShowError("We do not know that game."); return; }

        int requested;
        int.TryParse(Request.QueryString["course"], out requested);
        courseId = GameRepository.PickCourse(AuthService.CurrentUserId, requested);
        if (courseId == 0) { ShowError("Join a course first. The games use its words."); return; }

        if (!IsPostBack) BuildGame();
    }

    private void BuildGame()
    {
        DataRow course = CourseRepository.GetCourse(courseId);
        if (course == null) { ShowError("That course is not available."); return; }

        string lang = Convert.ToString(course["LanguageCode"]);
        Dictionary<string, object> payload = new Dictionary<string, object>();
        payload["game"] = game;
        payload["lang"] = lang;

        string help;
        switch (game)
        {
            case "match":
            {
                DataTable words = GameRepository.GetWords(courseId, 6, false, 0);
                if (words.Rows.Count < 6) { ShowError("This course needs at least 6 words for this game."); return; }
                payload["items"] = WordList(words, false);
                help = "Tap a word, then tap its meaning. Matching pairs turn green. Fewer mistakes means more XP.";
                break;
            }
            case "sentence":
            {
                DataTable words = GameRepository.GetWords(courseId, 40, true, 0);
                List<Dictionary<string, object>> items = new List<Dictionary<string, object>>();
                foreach (DataRow r in words.Rows)
                {
                    string sentence = Convert.ToString(r["ExampleSentence"]);
                    bool cjk = lang.StartsWith("zh") || lang.StartsWith("ja");
                    int pieces = cjk ? sentence.Replace(" ", "").Length : sentence.Split(' ').Length;
                    if (pieces > (cjk ? 12 : 9) || pieces < 3) continue;
                    Dictionary<string, object> it = new Dictionary<string, object>();
                    it["id"] = Convert.ToInt32(r["VocabID"]);
                    it["s"] = sentence;
                    it["t"] = Convert.ToString(r["ExampleTranslation"]);
                    items.Add(it);
                    if (items.Count == 5) break;
                }
                if (items.Count < 3) { ShowError("This course does not have enough example sentences for this game yet."); return; }
                payload["items"] = items;
                help = "Tap the pieces in the right order to build the sentence. Tap a piece in your answer to take it back.";
                break;
            }
            case "listening":
            {
                DataTable words = GameRepository.GetWords(courseId, 30, false, 0);
                if (words.Rows.Count < 8) { ShowError("This course needs at least 8 words for this game."); return; }
                payload["pool"] = WordList(words, true);
                help = "Listen to the word, then choose its meaning. You can replay the sound as often as you like. Eight rounds.";
                break;
            }
            case "speed":
            {
                DataTable words = GameRepository.GetWords(courseId, 40, false, 0);
                if (words.Rows.Count < 6) { ShowError("This course needs at least 6 words for this game."); return; }
                payload["pool"] = WordList(words, true);
                help = "Choose the right meaning as fast as you can. You have 60 seconds. Every correct answer is worth points.";
                break;
            }
            default: // daily
            {
                int seed = DateTime.Today.Year * 10000 + DateTime.Today.Month * 100 + DateTime.Today.Day;
                DataTable questions = GameRepository.GetWords(courseId, 5, false, seed);
                DataTable pool = GameRepository.GetWords(courseId, 40, false, 0);
                if (questions.Rows.Count < 5 || pool.Rows.Count < 6) { ShowError("This course needs more words for the daily challenge."); return; }

                // make sure the five question words are also in the pool the browser picks wrong answers from
                List<Dictionary<string, object>> poolList = WordList(pool, true);
                List<object> ids = new List<object>();
                HashSet<int> have = new HashSet<int>();
                foreach (Dictionary<string, object> p in poolList) have.Add((int)p["id"]);
                foreach (Dictionary<string, object> q in WordList(questions, true))
                {
                    ids.Add(q["id"]);
                    if (have.Add((int)q["id"])) poolList.Add(q);
                }
                payload["pool"] = poolList;
                payload["questionIds"] = ids;
                help = "Five questions, the same for everyone today. Choose the right meaning for each word. All five right earns a bonus.";
                break;
            }
        }

        litTitle.Text = Server.HtmlEncode(GameRules.Title(game));
        litCourse.Text = Server.HtmlEncode(Convert.ToString(course["Title"]));
        litHelp.Text = Server.HtmlEncode(help);
        litData.Text = JsonHelper.ScriptTag("gameData", payload);

        gameRoot.Attributes["data-score"] = hfScore.ClientID;
        gameRoot.Attributes["data-total"] = hfTotal.ClientID;
        gameRoot.Attributes["data-btn"] = btnFinish.ClientID;
        pnlGame.Visible = true;
    }

    private static List<Dictionary<string, object>> WordList(DataTable words, bool withPronunciation)
    {
        List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
        foreach (DataRow r in words.Rows)
        {
            Dictionary<string, object> w = new Dictionary<string, object>();
            w["id"] = Convert.ToInt32(r["VocabID"]);
            w["w"] = Convert.ToString(r["Word"]);
            w["t"] = Convert.ToString(r["Translation"]);
            if (withPronunciation) w["p"] = r["Pronunciation"] == DBNull.Value ? "" : Convert.ToString(r["Pronunciation"]);
            list.Add(w);
        }
        return list;
    }

    protected void btnFinish_Click(object sender, EventArgs e)
    {
        if (!GameRules.IsValidGame(game) || courseId == 0) return;
        int userId = AuthService.CurrentUserId;
        int score, total;
        int.TryParse(hfScore.Value, out score);
        int.TryParse(hfTotal.Value, out total);

        // Never trust numbers from the browser: clamp them first
        if (score < 0) score = 0;
        int fixedTotal = GameRules.FixedTotal(game);
        total = fixedTotal > 0 ? fixedTotal : Math.Max(1, Math.Min(total, 300));
        if (game != "match" && score > total) score = total;
        if (game == "match" && score > 100) score = 100;

        int xp = GameRules.Xp(game, score, total);
        if (game == "daily" && GameRepository.CountToday(userId, "daily") > 0) xp = 0;   // XP once per day

        GameRepository.Save(userId, game, score, total, xp);
        if (xp > 0) GamificationService.AwardActivity(userId, xp);
        List<string> badges = BadgeService.CheckAndAward(userId);

        litResultGame.Text = Server.HtmlEncode(GameRules.Title(game));
        litResultScore.Text = game == "match" ? score + "% accuracy" : score + " / " + total;
        string text = xp > 0 ? "You earned +" + xp + " XP." : (game == "daily" ? "You already earned today's daily XP, but replaying is great practice." : "Good practice!");
        if (badges.Count > 0) text += " New badge: " + BadgeService.Describe(badges) + "!";
        litResultText.Text = Server.HtmlEncode(text);
        lnkAgain.HRef = ResolveUrl("~/Member/Play.aspx?game=" + game + "&course=" + courseId);

        pnlGame.Visible = false;
        pnlResult.Visible = true;
    }

    private void ShowError(string message)
    {
        litError.Text = Server.HtmlEncode(message);
        pnlError.Visible = true;
        pnlGame.Visible = false;
    }
}
