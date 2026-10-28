using System;
using System.Text.RegularExpressions;

/// <summary>Contact form (INSERT into ContactMessages). Admins read the messages in the admin area.</summary>
public partial class Public_Contact : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Signed-in members get their name and email filled in
        if (!IsPostBack && Request.IsAuthenticated && AuthService.IsSignedIn)
        {
            txtName.Text = AuthService.CurrentName;
            txtEmail.Text = User.Identity.Name;
        }
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        pnlOk.Visible = false;
        pnlMsg.Visible = false;
        if (!Page.IsValid) return;

        // Robots fill in the hidden box: pretend it worked, but save nothing
        if (!string.IsNullOrEmpty(Request.Form["website"]))
        {
            pnlOk.Visible = true;
            return;
        }

        string name = txtName.Text.Trim();
        string email = UserRepository.NormalizeEmail(txtEmail.Text);
        string subject = ddlSubject.SelectedValue;
        string message = txtMessage.Text.Trim();

        if (name.Length == 0 || subject.Length == 0) { Show("Please fill in every field."); return; }
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { Show("Enter a valid email address."); return; }
        if (message.Length < 10 || message.Length > 2000) { Show("Your message needs 10 to 2000 characters."); return; }

        ContactRepository.Add(name, email, subject, message);
        txtMessage.Text = "";
        ddlSubject.SelectedIndex = 0;
        pnlOk.Visible = true;
    }

    private void Show(string text)
    {
        litMsg.Text = Server.HtmlEncode(text);
        pnlMsg.Visible = true;
    }
}
