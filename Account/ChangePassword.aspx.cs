using System;
using System.Text.RegularExpressions;

/// <summary>
/// Change your password (UPDATE). New admins are sent here straight after their first login
/// because they still have the temporary password from the email.
/// </summary>
public partial class Account_ChangePassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtConfirm.Attributes["data-match"] = txtNew.ClientID;
        if (IsPostBack) return;

        bool forced = Request.QueryString["forced"] == "1";
        pnlForced.Visible = forced;
        litSideTitle.Text = forced ? "One last step." : "Keep your account safe.";
        litSideText.Text = forced
            ? "The temporary password was sent by email, so only you should know the new one."
            : "Use a password you do not use anywhere else.";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;

        if (!Regex.IsMatch(txtNew.Text, @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$")) { Fail("Use 8 to 64 characters with at least one letter and one number.", txtNew); return; }
        if (txtNew.Text != txtConfirm.Text) { Fail("The two passwords do not match.", txtConfirm); return; }
        if (txtNew.Text == txtCurrent.Text) { Fail("Choose a password that is different from the current one.", txtNew); return; }

        string error = UserRepository.ChangePassword(AuthService.CurrentUserId, txtCurrent.Text, txtNew.Text);
        if (error != null) { Fail(error, txtCurrent); return; }

        UserInfo user = UserRepository.GetById(AuthService.CurrentUserId);
        if (user != null) AuthService.Refresh(user);
        Response.Redirect(AuthService.HomeUrl(AuthService.CurrentRole));
    }

    private void Fail(string message, System.Web.UI.WebControls.TextBox box)
    {
        litMsg.Text = Server.HtmlEncode(message);
        pnlMsg.Visible = true;
        box.CssClass = "has-error";
    }
}
