using System;
using System.Data;

/// <summary>The quizzes of the courses the member joined, with best score and number of attempts (SELECT).</summary>
public partial class Member_Quizzes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        DataTable quizzes = QuizRepository.GetForUser(AuthService.CurrentUserId);
        rptQuizzes.DataSource = quizzes;
        rptQuizzes.DataBind();
        pnlEmpty.Visible = quizzes.Rows.Count == 0;
    }

    protected string TimeText(object minutes)
    {
        int m = Convert.ToInt32(minutes);
        return m > 0 ? m + " minutes" : "No time limit";
    }

    protected string BestText(object bestPercent, object attempts)
    {
        int tries = Convert.ToInt32(attempts);
        if (tries == 0 || bestPercent == DBNull.Value) return "Not tried yet";
        return "Best " + Convert.ToInt32(bestPercent) + "% (" + tries + (tries == 1 ? " try)" : " tries)");
    }
}
