using System;

/// <summary>Friendly page for unexpected errors (the details are written to App_Data/error-log.txt).</summary>
public partial class ErrorPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.TrySkipIisCustomErrors = true;
        Response.StatusCode = 500;
    }
}
