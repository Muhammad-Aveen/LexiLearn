using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;

/// <summary>
/// Takes a quiz. The questions are written into the page as ordinary form fields (q_12 and so on).
/// When the form is submitted the server loads the right answers from the database and marks everything itself.
/// </summary>
public partial class Member_Quiz : System.Web.UI.Page
{
    private int quizId;
    private DataRow quiz;
    private bool allowed;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out quizId)) { ShowError("We could not find that quiz."); return; }
        quiz = QuizRepository.GetQuiz(quizId);
        if (quiz == null) { ShowError("We could not find that quiz."); return; }

        int courseId = Convert.ToInt32(quiz["CourseID"]);
        if (!CourseRepository.IsEnrolled(AuthService.CurrentUserId, courseId))
        {
            Response.Redirect("~/Public/CourseDetails.aspx?id=" + courseId + "&need=1");
            return;
        }
        allowed = true;

        if (!IsPostBack) ShowQuiz();
    }

    private void ShowQuiz()
    {
        DataTable questions = QuizRepository.GetQuestions(quizId);
        if (questions.Rows.Count == 0) { ShowError("This quiz has no questions yet."); return; }

        litTitle.Text = Server.HtmlEncode(Convert.ToString(quiz["Title"]));
        litCourse.Text = Server.HtmlEncode(Convert.ToString(quiz["CourseTitle"]));
        Page.Title = Convert.ToString(quiz["Title"]);

        int minutes = Convert.ToInt32(quiz["TimeLimit"]);
        if (minutes > 0)
        {
            quizTimer.Visible = true;
            quizTimer.Attributes["data-seconds"] = (minutes * 60).ToString();
            quizTimer.Attributes["data-btn"] = btnSubmit.ClientID;
            quizTimer.InnerText = minutes + ":00";
        }

        StringBuilder sb = new StringBuilder();
        sb.Append("<ol class=\"questions\">");
        int n = 0;
        foreach (DataRow q in questions.Rows)
        {
            n++;
            int id = Convert.ToInt32(q["QuestionID"]);
            sb.Append("<li class=\"question\"><fieldset><legend>").Append(HttpUtility.HtmlEncode(Convert.ToString(q["QuestionText"]))).Append("</legend>");
            if (Convert.ToString(q["QuestionType"]) == "MCQ")
            {
                string[] letters = { "A", "B", "C", "D" };
                string[] cols = { "OptionA", "OptionB", "OptionC", "OptionD" };
                for (int k = 0; k < 4; k++)
                {
                    string text = q[cols[k]] == DBNull.Value ? "" : Convert.ToString(q[cols[k]]);
                    if (text.Length == 0) continue;
                    sb.Append("<label class=\"opt\"><input type=\"radio\" name=\"q_").Append(id).Append("\" value=\"").Append(letters[k]).Append("\" /> <span>")
                      .Append(HttpUtility.HtmlEncode(text)).Append("</span></label>");
                }
            }
            else
            {
                sb.Append("<div class=\"field\"><input type=\"text\" class=\"ans\" name=\"q_").Append(id)
                  .Append("\" maxlength=\"100\" autocomplete=\"off\" autocapitalize=\"off\" spellcheck=\"false\" aria-label=\"Your answer\" placeholder=\"Type your answer\" /></div>");
            }
            sb.Append("</fieldset></li>");
        }
        sb.Append("</ol>");
        litQuestions.Text = sb.ToString();
        pnlQuiz.Visible = true;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!allowed) return;
        int userId = AuthService.CurrentUserId;
        DataTable questions = QuizRepository.GetQuestions(quizId);
        if (questions.Rows.Count == 0) return;

        int score = 0, number = 0;
        StringBuilder review = new StringBuilder();
        foreach (DataRow q in questions.Rows)
        {
            number++;
            int id = Convert.ToInt32(q["QuestionID"]);
            string given = (Request.Form["q_" + id] ?? "").Trim();
            string type = Convert.ToString(q["QuestionType"]);
            bool correct;
            string yourText, rightText;

            if (type == "MCQ")
            {
                string right = Convert.ToString(q["CorrectAnswer"]).Trim().ToUpperInvariant();
                correct = given.Length > 0 && string.Equals(given, right, StringComparison.OrdinalIgnoreCase);
                yourText = OptionText(q, given);
                rightText = OptionText(q, right);
            }
            else
            {
                string accepted = Convert.ToString(q["CorrectText"]);
                correct = QuizGrader.IsTextCorrect(given, accepted);
                yourText = given;
                rightText = accepted.Split('|')[0];
            }
            if (correct) score++;

            review.Append("<div class=\"review ").Append(correct ? "right" : "wrong").Append("\">");
            review.Append("<div class=\"rq\">").Append(number).Append(". ").Append(HttpUtility.HtmlEncode(Convert.ToString(q["QuestionText"]))).Append("</div>");
            review.Append("<div>Your answer: <strong>").Append(yourText.Length == 0 ? "(no answer)" : HttpUtility.HtmlEncode(yourText)).Append("</strong>")
                  .Append(correct ? " &mdash; correct" : " &mdash; not quite").Append("</div>");
            if (!correct) review.Append("<div>Right answer: <strong>").Append(HttpUtility.HtmlEncode(rightText)).Append("</strong></div>");
            string why = q["Explanation"] == DBNull.Value ? "" : Convert.ToString(q["Explanation"]);
            if (why.Length > 0) review.Append("<div class=\"why\">").Append(HttpUtility.HtmlEncode(why)).Append("</div>");
            review.Append("</div>");
        }

        int total = questions.Rows.Count;
        int percent = score * 100 / total;
        int passMark = Convert.ToInt32(quiz["PassMark"]);
        bool passed = percent >= passMark;

        // XP only for the first 3 tries of the same quiz each day, so quizzes cannot be farmed
        bool giveXp = QuizRepository.CountAttemptsToday(userId, quizId) < 3;
        QuizRepository.SaveAttempt(userId, quizId, score, total);

        int xp = 0;
        if (giveXp)
        {
            xp = score * 3 + (passed ? 10 : 0) + (score == total ? 10 : 0);
            if (xp > 0) GamificationService.AwardActivity(userId, xp);
        }
        List<string> badges = BadgeService.CheckAndAward(userId);

        litResultTitle.Text = Server.HtmlEncode(Convert.ToString(quiz["Title"]));
        litResultScore.Text = score + " / " + total + " (" + percent + "%)";
        string text = passed ? "You passed! The pass mark is " + passMark + "%." : "Not passed this time. The pass mark is " + passMark + "%. Review the answers below and try again.";
        text += xp > 0 ? " +" + xp + " XP." : (giveXp ? "" : " (You have already earned XP from this quiz 3 times today.)");
        if (badges.Count > 0) text += " New badge: " + BadgeService.Describe(badges) + "!";
        litResultText.Text = Server.HtmlEncode(text);
        litReview.Text = review.ToString();
        lnkRetry.HRef = ResolveUrl("~/Member/Quiz.aspx?id=" + quizId);

        pnlQuiz.Visible = false;
        pnlResult.Visible = true;
    }

    private static string OptionText(DataRow q, string letter)
    {
        string col = letter == "A" ? "OptionA" : letter == "B" ? "OptionB" : letter == "C" ? "OptionC" : letter == "D" ? "OptionD" : null;
        if (col == null || q[col] == DBNull.Value) return "";
        return Convert.ToString(q[col]);
    }

    private void ShowError(string message)
    {
        litError.Text = Server.HtmlEncode(message);
        pnlError.Visible = true;
        pnlQuiz.Visible = false;
    }
}
