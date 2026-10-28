using System;

/// <summary>
/// Step 1 of password reset. The visitor always goes to the code page, whether or not the email exists,
/// so nobody can use this page to find out which emails are registered.
/// </summary>
public partial class Account_ForgotPassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.IsAuthenticated && AuthService.IsSignedIn)
            Response.Redirect(AuthService.HomeUrl(AuthService.CurrentRole));
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string email = UserRepository.NormalizeEmail(txtEmail.Text);
        UserInfo user = UserRepository.GetByEmail(email);
        Session["DemoOtp"] = null;

        if (user != null && user.IsEmailVerified && user.Status != "Suspended" &&
            OtpService.SecondsUntilResend(email, "Reset") == 0)
        {
            string code = OtpService.Create(email, "Reset");
            string mailError;
            if (!EmailService.SendOtp(email, code, "Reset", out mailError))
            {
                litMsg.Text = Server.HtmlEncode(mailError);
                pnlMsg.Visible = true;
                return;
            }
            if (EmailService.IsDemoMode) Session["DemoOtp"] = code;
        }

        Session["OtpEmail"] = email;
        Session["OtpPurpose"] = "Reset";
        Response.Redirect("~/Account/VerifyOtp.aspx");
    }
}
