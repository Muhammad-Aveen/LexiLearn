using System;

/// <summary>
/// The page an invited admin lands on. Opening the link only SHOWS the invitation (so email scanners that
/// open links cannot use it up); the account is created when the person presses the Accept button.
/// </summary>
public partial class Account_AcceptInvite : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        string error;
        string email = AdminTeamService.Peek(Request.QueryString["token"], out error);
        if (email == null)
        {
            litError.Text = Server.HtmlEncode(error);
            pnlError.Visible = true;
            return;
        }
        litEmail.Text = Server.HtmlEncode(email);
        pnlConfirm.Visible = true;
    }

    protected void btnAccept_Click(object sender, EventArgs e)
    {
        AcceptResult result = AdminTeamService.Accept(Request.QueryString["token"]);
        pnlConfirm.Visible = false;

        if (!result.Ok)
        {
            litError.Text = Server.HtmlEncode(result.Error);
            pnlError.Visible = true;
            return;
        }

        litDone.Text = Server.HtmlEncode(result.Upgraded
            ? "Your account " + result.Email + " is now an admin account. Log in with your usual password."
            : "Your admin account is ready. We emailed your temporary password to " + result.Email + ". Log in with it, then choose your own password.");
        if (result.TempPassword != null)
        {
            litTemp.Text = Server.HtmlEncode(result.TempPassword);
            pnlDemo.Visible = true;
        }
        pnlDone.Visible = true;
    }
}
