using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>Admin: manage vocabulary (INSERT, SELECT, UPDATE, DELETE). Shows at most 300 words at a time, filtered by lesson.</summary>
public partial class Admin_Vocabulary : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        DataTable lessons = ContentAdminRepository.GetLessonOptions();
        ddlFilter.DataSource = lessons;
        ddlFilter.DataTextField = "Label";
        ddlFilter.DataValueField = "LessonID";
        ddlFilter.DataBind();
        ddlFilter.Items.Insert(0, new ListItem("All lessons", "0"));

        ddlLesson.DataSource = lessons;
        ddlLesson.DataTextField = "Label";
        ddlLesson.DataValueField = "LessonID";
        ddlLesson.DataBind();
        ddlLesson.Items.Insert(0, new ListItem("Choose a lesson", "0"));

        int lessonId = ToInt(Request.QueryString["lesson"]);
        if (ddlFilter.Items.FindByValue(lessonId.ToString()) != null) ddlFilter.SelectedValue = lessonId.ToString();

        BindList();
        if (Request.QueryString["new"] == "1") ShowForm(0);
    }

    private void BindList()
    {
        DataTable t = ContentAdminRepository.GetVocabulary(0, ToInt(ddlFilter.SelectedValue));
        rpt.DataSource = t;
        rpt.DataBind();
        pnlEmpty.Visible = t.Rows.Count == 0;
        litCount.Text = t.Rows.Count == 0 ? "" : "Showing " + t.Rows.Count + (t.Rows.Count == 300 ? " (the first 300; choose a lesson to narrow it down)" : " words");
    }

    protected void ddlFilter_Changed(object sender, EventArgs e) { pnlForm.Visible = false; BindList(); }
    protected void btnNew_Click(object sender, EventArgs e) { ShowForm(0); }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlForm.Visible = false; }

    private void ShowForm(int id)
    {
        hfId.Value = id.ToString();
        txtWord.Text = txtTranslation.Text = txtPron.Text = txtExample.Text = txtExampleTr.Text = txtAudio.Text = "";
        ddlLesson.SelectedValue = ddlFilter.SelectedValue;
        litFormTitle.Text = "Add a word";
        if (id > 0)
        {
            DataRow r = ContentAdminRepository.GetVocab(id);
            if (r == null) { Flash(pnlMsg, litMsg, "That word no longer exists.", false); BindList(); return; }
            txtWord.Text = Convert.ToString(r["Word"]);
            txtTranslation.Text = Convert.ToString(r["Translation"]);
            txtPron.Text = r["Pronunciation"] == DBNull.Value ? "" : Convert.ToString(r["Pronunciation"]);
            txtExample.Text = r["ExampleSentence"] == DBNull.Value ? "" : Convert.ToString(r["ExampleSentence"]);
            txtExampleTr.Text = r["ExampleTranslation"] == DBNull.Value ? "" : Convert.ToString(r["ExampleTranslation"]);
            txtAudio.Text = r["AudioURL"] == DBNull.Value ? "" : Convert.ToString(r["AudioURL"]);
            ddlLesson.SelectedValue = Convert.ToString(r["LessonID"]);
            litFormTitle.Text = "Edit " + txtWord.Text;
        }
        pnlForm.Visible = true;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        if (e.CommandName == "edit") { ShowForm(id); return; }
        if (e.CommandName == "delete")
        {
            DataRow r = ContentAdminRepository.GetVocab(id);
            ContentAdminRepository.DeleteVocab(id);
            Log("Deleted word", "Vocabulary", id, r == null ? "" : Convert.ToString(r["Word"]));
            Flash(pnlMsg, litMsg, "Word deleted.", true);
            BindList();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        int id = ToInt(hfId.Value), savedId;
        int lessonId = ToInt(ddlLesson.SelectedValue);
        if (lessonId == 0) { Flash(pnlMsg, litMsg, "Choose a lesson.", false); return; }

        string audio = txtAudio.Text.Trim();
        if (audio.Length > 0 && ContentHelper.SafeMediaUrl(audio).Length == 0)
        {
            Flash(pnlMsg, litMsg, "The audio address must start with https://, http:// or ~/", false);
            return;
        }

        ContentAdminRepository.SaveVocab(id, lessonId, txtWord.Text.Trim(), txtTranslation.Text.Trim(), Opt(txtPron.Text), Opt(audio),
            Opt(txtExample.Text), Opt(txtExampleTr.Text), out savedId);
        Log(id == 0 ? "Added word" : "Edited word", "Vocabulary", savedId, txtWord.Text.Trim());
        Flash(pnlMsg, litMsg, "Word saved.", true);
        pnlForm.Visible = false;
        BindList();
    }

    private static string Opt(string text)
    {
        text = (text ?? "").Trim();
        return text.Length == 0 ? null : text;
    }
}
