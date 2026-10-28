using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

/// <summary>
/// Registration (INSERT). Validates the form, saves a "Pending" member, emails a 6-digit code
/// and sends the visitor to the verification page.
/// </summary>
public partial class Account_Register : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtConfirm.Attributes["data-match"] = txtPassword.ClientID;
        if (Request.IsAuthenticated && AuthService.IsSignedIn)
        {
            Response.Redirect(AuthService.HomeUrl(AuthService.CurrentRole));
            return;
        }

        if (!IsPostBack)
        {
            DataTable languages = LanguageRepository.GetActive();
            ddlLanguage.DataSource = languages;
            ddlLanguage.DataTextField = "LanguageName";
            ddlLanguage.DataValueField = "LanguageID";
            ddlLanguage.DataBind();
            ddlLanguage.Items.Insert(0, new ListItem("Choose a language", "0"));

            // The home page links here with ?lang=ID to pre-select a language
            int preselect;
            if (int.TryParse(Request.QueryString["lang"], out preselect) && ddlLanguage.Items.FindByValue(preselect.ToString()) != null)
                ddlLanguage.SelectedValue = preselect.ToString();
        }
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        pnlEmailTaken.Visible = false;
        txtEmail.CssClass = "";

        // Server-side checks too (browser validation can be bypassed)
        string name = txtName.Text.Trim();
        string email = UserRepository.NormalizeEmail(txtEmail.Text);
        string password = txtPassword.Text;

        if (name.Length < 2) { Show("Your name needs at least 2 characters."); return; }
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { Show("Enter a valid email address."); return; }
        if (!Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$")) { Show("Use 8 to 64 characters with at least one letter and one number."); return; }
        if (password != txtConfirm.Text) { txtConfirm.CssClass = "has-error"; Show("The two passwords do not match."); return; }

        int languageId;
        if (!int.TryParse(ddlLanguage.SelectedValue, out languageId) || languageId <= 0) { Show("Choose a language to start with."); return; }

        int goal;
        if (!int.TryParse(rblGoal.SelectedValue, out goal) || (goal != 3 && goal != 5 && goal != 10)) goal = 5;

        // Already registered and verified? Say so right under the email box.
        UserInfo existing = UserRepository.GetByEmail(email);
        if (existing != null && existing.IsEmailVerified) { ShowEmailTaken(); return; }

        string error = UserRepository.RegisterPending(name, email, PasswordHasher.Hash(password), languageId, goal);
        if (error == UserRepository.ErrEmailTaken) { ShowEmailTaken(); return; }
        if (error != null) { Show(error); return; }

        // Email the OTP (skipped if a code was sent less than 60 seconds ago)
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
    }

    private void ShowEmailTaken()
    {
        pnlEmailTaken.Visible = true;
        txtEmail.CssClass = "has-error";
        txtEmail.Focus();
    }

    private void Show(string message)
    {
        litMsg.Text = Server.HtmlEncode(message);
        pnlMsg.Visible = true;
    }
}
