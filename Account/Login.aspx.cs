using System;

/// <summary>
/// Login. Checks the password hash, locks the account for 15 minutes after 5 wrong tries,
/// sends unverified accounts back to the OTP page, and routes admins and members to their own area.
/// </summary>
public partial class Account_Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.IsAuthenticated && AuthService.IsSignedIn)
        {
            Response.Redirect(AuthService.HomeUrl(AuthService.CurrentRole));
            return;
        }
        if (!IsPostBack && Request.QueryString["reset"] == "1")
            pnlOk.Visible = true;
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        const string wrong = "Email or password is incorrect.";
        string email = UserRepository.NormalizeEmail(txtEmail.Text);
        UserInfo user = UserRepository.GetByEmail(email);

        if (user == null) { Show(wrong); MarkBoth(); return; }

        // Locked out?
        if (user.LockoutUntil.HasValue)
        {
            if (user.LockoutUntil.Value > DateTime.Now)
            {
                int minutes = (int)Math.Ceiling((user.LockoutUntil.Value - DateTime.Now).TotalMinutes);
                Show("Too many wrong tries. Try again in " + minutes + " minute(s), or reset your password.");
                return;
            }
            UserRepository.ClearLockout(user.UserID);   // lock time has passed
        }

        if (!PasswordHasher.Verify(txtPassword.Text, user.PasswordHash))
        {
            UserRepository.RegisterFailedLogin(user.UserID);
            Show(wrong);
            MarkBoth();
            return;
        }

        if (user.Status == "Suspended")
        {
            Show("This account has been suspended. Please contact an administrator.");
            return;
        }

        // Password is right but the email was never confirmed: send a fresh code
        if (!user.IsEmailVerified)
        {
            if (OtpService.SecondsUntilResend(email, "Register") == 0)
            {
                string code = OtpService.Create(email, "Register");
                string mailError;
                if (!EmailService.SendOtp(email, code, "Register", out mailError)) { Show(mailError); return; }
                Session["DemoOtp"] = EmailService.IsDemoMode ? code : null;
            }
            Session["OtpEmail"] = email;
            Session["OtpPurpose"] = "Register";
            Response.Redirect("~/Account/VerifyOtp.aspx");
            return;
        }

        UserRepository.RegisterSuccessfulLogin(user.UserID);
        AuthService.SignIn(user, chkRemember.Checked);

        if (user.MustChangePassword)
        {
            Response.Redirect("~/Account/ChangePassword.aspx?forced=1");
            return;
        }

        string fallback = ResolveUrl(AuthService.HomeUrl(user.Role));
        Response.Redirect(AuthService.SafeReturnUrl(Request.QueryString["ReturnUrl"], fallback));
    }

    /// <summary>Red border and shake on both boxes (we do not say which one was wrong).</summary>
    private void MarkBoth()
    {
        txtEmail.CssClass = "has-error";
        txtPassword.CssClass = "has-error";
    }

    private void Show(string message)
    {
        litMsg.Text = Server.HtmlEncode(message);
        pnlMsg.Visible = true;
    }
}
