using System;
using System.Web;

/// <summary>Lists the active languages from the database (SELECT) with course and word counts.</summary>
public partial class Public_Languages : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rptLanguages.DataSource = LanguageRepository.GetWithCounts();
            rptLanguages.DataBind();
        }
    }

    /// <summary>A "Hear it" button for languages we have a sample word for.</summary>
    protected string SayButton(object languageCode)
    {
        string code = languageCode as string;
        string word = ContentHelper.SampleWord(code);
        if (word.Length == 0) return "";
        return "<button type=\"button\" class=\"btn btn-mint btn-sm\" data-speak=\"" + HttpUtility.HtmlAttributeEncode(word) +
               "\" data-lang=\"" + HttpUtility.HtmlAttributeEncode(code) + "\" data-note=\"langNote\">Hear \"" +
               HttpUtility.HtmlEncode(word) + "\"</button>";
    }
}
