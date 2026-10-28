using System;
using System.Text.RegularExpressions;

/// <summary>Step 3 of password reset (UPDATE). Only reachable after a correct emailed code.</summary>
public partial class Account_ResetPassword : System.Web.UI.Page
{
    private string email;

    protected void Page_Load(object sender, EventArgs e)
    {
        txtConfirm.Attributes["data-match"] = txtPassword.ClientID;
        email = Session["ResetEmail"] as string;
        if (string.IsNullOrEmpty(email))
            Response.Redirect("~/Account/ForgotPassword.aspx");
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        string password = txtPassword.Text;
        if (!Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$"))
        {
            litMsg.Text = Server.HtmlEncode("Use 8 to 64 characters with at least one letter and one number.");
            pnlMsg.Visible = true;
            return;
        }
        if (password != txtConfirm.Text)
        {
            txtConfirm.CssClass = "has-error";
            litMsg.Text = Server.HtmlEncode("The two passwords do not match.");
            pnlMsg.Visible = true;
            return;
        }

        UserRepository.SetPassword(email, PasswordHasher.Hash(password));
        Session.Remove("ResetEmail");
        Response.Redirect("~/Account/Login.aspx?reset=1");
    }
}
