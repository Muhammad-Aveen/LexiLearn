using System;
using System.Web.UI;

/// <summary>Layout for the signed-in member pages: side menu on the left, page on the right.</summary>
public partial class MemberMaster : MasterPage
{
    protected string Active(params string[] pages)
    {
        string path = Request.Url.AbsolutePath;
        foreach (string page in pages)
        {
            if (path.EndsWith("/" + page, StringComparison.OrdinalIgnoreCase)) return "active";
        }
        return "";
    }

    /// <summary>Gives screen readers the "you are here" hint for the current menu link.</summary>
    protected string Current(params string[] pages)
    {
        return Active(pages).Length > 0 ? " aria-current=\"page\"" : "";
    }
}
