using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: manage the questions of one quiz (INSERT, SELECT, UPDATE, DELETE). Multiple choice and typed answers.</summary>
public partial class Admin_Questions : AdminPage
{
    private int quizId;

    protected void Page_Load(object sender, EventArgs e)
    {
        quizId = ToInt(Request.QueryString["quiz"]);
        DataRow quiz = ContentAdminRepository.GetQuizRow(quizId);
        if (quiz == null) { pnlNotFound.Visible = true; pnlPage.Visible = false; return; }

        pnlPage.Visible = true;
        if (IsPostBack) return;
        litTitle.Text = Server.HtmlEncode(Convert.ToString(quiz["Title"]));
        litCourse.Text = Server.HtmlEncode(Convert.ToString(quiz["CourseTitle"]));
        BindList();
    }

    private void BindList()
    {
        DataTable t = QuizRepository.GetQuestions(quizId);
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
        litSummary.Text = t.Rows.Count + (t.Rows.Count == 1 ? " question" : " questions");
    }

    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }
    protected void ddlType_Changed(object sender, EventArgs e) { ApplyType(); }

    private void ApplyType()
    {
        bool mcq = ddlType.SelectedValue == "MCQ";
        pnlMcq.Visible = mcq;
        pnlFill.Visible = !mcq;
    }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        ddlType.SelectedValue = "MCQ";
        txtText.Text = txtA.Text = txtB.Text = txtC.Text = txtD.Text = txtCorrectText.Text = txtExplain.Text = "";
        ddlCorrect.SelectedValue = "A";
        litFormTitle.Text = "Add a question";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetQuestion(id);
            if (r == null || Convert.ToInt32(r["QuizID"]) != quizId) { Flash(pnlMsg, litMsg, "That question no longer exists.", false); BindList(); return; }
            ddlType.SelectedValue = Convert.ToString(r["QuestionType"]);
            txtText.Text = Convert.ToString(r["QuestionText"]);
            txtA.Text = Text(r["OptionA"]); txtB.Text = Text(r["OptionB"]); txtC.Text = Text(r["OptionC"]); txtD.Text = Text(r["OptionD"]);
            if (r["CorrectAnswer"] != DBNull.Value && ddlCorrect.Items.FindByValue(Convert.ToString(r["CorrectAnswer"]).Trim()) != null)
                ddlCorrect.SelectedValue = Convert.ToString(r["CorrectAnswer"]).Trim();
            txtCorrectText.Text = Text(r["CorrectText"]);
            txtExplain.Text = Text(r["Explanation"]);
            litFormTitle.Text = "Edit question";
        }
        ApplyType();
        pnlForm.Visible = true;
    }

    private static string Text(object value) { return value == DBNull.Value ? "" : Convert.ToString(value); }
    private static string Opt(string text) { text = (text ?? "").Trim(); return text.Length == 0 ? null : text; }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") { ShowForm(id); return; }
        if (e.CommandName == "delete")
        {
            DataRow r = ContentAdminRepository.GetQuestion(id);
            if (r != null && Convert.ToInt32(r["QuizID"]) == quizId)
            {
                ContentAdminRepository.DeleteQuestion(id);
                Log("Deleted question", "Question", id, Convert.ToString(r["QuestionText"]));
                Flash(pnlMsg, litMsg, "Question deleted.", true);
            }
            BindList();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        string type = ddlType.SelectedValue;
        string a = null, b = null, c = null, d = null, letter = null, correctText = null;

        if (type == "MCQ")
        {
            a = Opt(txtA.Text); b = Opt(txtB.Text); c = Opt(txtC.Text); d = Opt(txtD.Text);
            letter = ddlCorrect.SelectedValue;
            if (a == null || b == null) { Flash(pnlMsg, litMsg, "A multiple choice question needs at least options A and B.", false); return; }
            string chosen = letter == "A" ? a : letter == "B" ? b : letter == "C" ? c : d;
            if (chosen == null) { Flash(pnlMsg, litMsg, "The correct option (" + letter + ") is empty. Fill it in or choose another letter.", false); return; }
        }
        else
        {
            correctText = Opt(txtCorrectText.Text);
            if (correctText == null) { Flash(pnlMsg, litMsg, "Enter the right answer for a typed question.", false); return; }
        }

        ContentAdminRepository.SaveQuestion(id, quizId, type, txtText.Text.Trim(), a, b, c, d, letter, correctText, Opt(txtExplain.Text), out savedId);
        Log(id == 0 ? "Added question" : "Edited question", "Question", savedId, txtText.Text.Trim());
        Flash(pnlMsg, litMsg, "Question saved.", true);
        pnlForm.Visible = false;
        BindList();
    }

    protected string AnswerText(object item)
    {
        DataRowView r = (DataRowView)item;
        if (Convert.ToString(r["QuestionType"]) == "MCQ")
        {
            string letter = Convert.ToString(r["CorrectAnswer"]).Trim();
            string col = letter == "A" ? "OptionA" : letter == "B" ? "OptionB" : letter == "C" ? "OptionC" : "OptionD";
            return letter + ": " + (r[col] == DBNull.Value ? "" : Convert.ToString(r[col]));
        }
        return Convert.ToString(r["CorrectText"]);
    }
}
