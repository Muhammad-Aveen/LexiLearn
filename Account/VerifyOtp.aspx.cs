using System;
using System.Web.UI.WebControls;

/// <summary>
/// Checks the emailed 6-digit code. Used for two purposes:
///   Register - verifies the new account, signs the member in, continues to onboarding.
///   Reset    - allows the visitor to choose a new password.
/// </summary>
public partial class Account_VerifyOtp : System.Web.UI.Page
{
    private string email;
    private string purpose;

    protected int ResendSeconds { get; private set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        email = Session["OtpEmail"] as string;
        purpose = Session["OtpPurpose"] as string;

        if (string.IsNullOrEmpty(email) || (purpose != "Register" && purpose != "Reset"))
        {
            Response.Redirect("~/Account/Login.aspx");
            return;
        }

        litEmail.Text = Server.HtmlEncode(MaskEmail(email));
        ResendSeconds = OtpService.SecondsUntilResend(email, purpose);

        // Demo mode: show the code on screen instead of emailing it
        string demo = Session["DemoOtp"] as string;
        if (EmailService.IsDemoMode && !string.IsNullOrEmpty(demo))
        {
            litDemoCode.Text = Server.HtmlEncode(demo);
            pnlDemo.Visible = true;
        }
    }

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        OtpResult result = OtpService.Verify(email, purpose, txtCode.Text);

        if (result == OtpResult.Ok)
        {
            Session.Remove("OtpEmail");
            Session.Remove("OtpPurpose");
            Session.Remove("DemoOtp");

            if (purpose == "Register")
            {
                UserRepository.MarkVerified(email);
                UserInfo user = UserRepository.GetByEmail(email);
                if (user == null || user.Status != "Active")
                {
                    Response.Redirect("~/Account/Login.aspx");
                    return;
                }
                UserRepository.RegisterSuccessfulLogin(user.UserID);
                AuthService.SignIn(user, false);
                Response.Redirect("~/Account/Onboarding.aspx");
            }
            else
            {
                Session["ResetEmail"] = email;
                Response.Redirect("~/Account/ResetPassword.aspx");
            }
            return;
        }

        // For password reset we never reveal whether the account exists, so "no code" looks like "wrong code".
        if (result == OtpResult.NotFound && purpose == "Reset") result = OtpResult.Invalid;

        switch (result)
        {
            case OtpResult.Expired:
                ShowError("This code has expired. Request a new one below."); break;
            case OtpResult.TooManyAttempts:
                ShowError("Too many wrong tries. Request a new code below."); break;
            case OtpResult.NotFound:
                ShowError("There is no active code for this email. Request a new one below."); break;
            default:
                ShowError("That code is not correct. Check the email and try again."); break;
        }
        txtCode.Text = "";
        txtCode.CssClass = "otp-input has-error";
    }

    protected void btnResend_Click(object sender, EventArgs e)
    {
        int wait = OtpService.SecondsUntilResend(email, purpose);
        if (wait > 0)
        {
            ShowError("Please wait " + wait + " seconds before asking for another code.");
            return;
        }

        UserInfo user = UserRepository.GetByEmail(email);
        bool allowed = user != null && user.Status != "Suspended" &&
                       (purpose == "Register" ? !user.IsEmailVerified : user.IsEmailVerified);

        if (allowed)
        {
            string code = OtpService.Create(email, purpose);
            string mailError;
            if (!EmailService.SendOtp(email, code, purpose, out mailError)) { ShowError(mailError); return; }
            Session["DemoOtp"] = EmailService.IsDemoMode ? code : null;
        }

        pnlMsg.CssClass = "alert alert-ok";
        litMsg.Text = Server.HtmlEncode("If the account exists, a new code is on its way.");
        pnlMsg.Visible = true;
        ResendSeconds = OtpService.SecondsUntilResend(email, purpose);

        string demo = Session["DemoOtp"] as string;
        if (EmailService.IsDemoMode && !string.IsNullOrEmpty(demo))
        {
            litDemoCode.Text = Server.HtmlEncode(demo);
            pnlDemo.Visible = true;
        }
    }

    private void ShowError(string message)
    {
        pnlMsg.CssClass = "alert alert-error";
        litMsg.Text = Server.HtmlEncode(message);
        pnlMsg.Visible = true;
    }

    /// <summary>a***@gmail.com</summary>
    private static string MaskEmail(string value)
    {
        int at = value.IndexOf('@');
        if (at <= 1) return value;
        return value.Substring(0, 1) + "***" + value.Substring(at);
    }
}
