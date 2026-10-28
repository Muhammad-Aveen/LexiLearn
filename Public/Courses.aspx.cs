using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// Course catalogue (SELECT) with filters. Searching redirects to a URL like Courses.aspx?lang=2&amp;q=food
/// so a result page can be bookmarked or shared.
/// </summary>
public partial class Public_Courses : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        ddlLanguage.DataSource = LanguageRepository.GetActive();
        ddlLanguage.DataTextField = "LanguageName";
        ddlLanguage.DataValueField = "LanguageID";
        ddlLanguage.DataBind();
        ddlLanguage.Items.Insert(0, new ListItem("All languages", "0"));

        int languageId;
        int.TryParse(Request.QueryString["lang"], out languageId);
        if (ddlLanguage.Items.FindByValue(languageId.ToString()) != null) ddlLanguage.SelectedValue = languageId.ToString(); else languageId = 0;

        string level = Request.QueryString["level"] ?? "";
        if (level != "A1" && level != "A2" && level != "B1") level = "";
        ddlLevel.SelectedValue = level;

        string text = (Request.QueryString["q"] ?? "").Trim();
        if (text.Length > 60) text = text.Substring(0, 60);
        txtSearch.Text = text;

        DataTable courses = CourseRepository.Search(languageId, level, text);
        rptCourses.DataSource = courses;
        rptCourses.DataBind();
        pnlEmpty.Visible = courses.Rows.Count == 0;
        litCount.Text = courses.Rows.Count == 0 ? "" : "Showing " + courses.Rows.Count + (courses.Rows.Count == 1 ? " course" : " courses");
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string url = "~/Public/Courses.aspx?lang=" + ddlLanguage.SelectedValue +
                     "&level=" + Server.UrlEncode(ddlLevel.SelectedValue) +
                     "&q=" + Server.UrlEncode(txtSearch.Text.Trim());
        Response.Redirect(url);
    }
}
