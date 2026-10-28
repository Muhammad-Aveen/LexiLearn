using System;

/// <summary>Signs the user out and returns to the home page.</summary>
public partial class Account_Logout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        AuthService.SignOut();
        Response.Redirect("~/Default.aspx");
    }
}
