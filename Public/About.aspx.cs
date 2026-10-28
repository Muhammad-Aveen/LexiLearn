using System;

/// <summary>Information page. The call-to-action changes when the visitor is already signed in.</summary>
public partial class Public_About : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        phGuest.Visible = !signedIn;
        phMember.Visible = signedIn;
        if (signedIn) lnkDash.HRef = AuthService.HomeUrl(AuthService.CurrentRole);
    }
}
