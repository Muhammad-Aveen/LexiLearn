using System;

/// <summary>Admin: change your own display name (UPDATE). The password is changed on its own page.</summary>
public partial class Admin_MyAccount : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        litEmail.Text = Server.HtmlEncode(Me.Email);
        litLevel.Text = AdminTeamService.LevelName(Level);
        txtName.Text = Me.FullName;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string name = txtName.Text.Trim();
        if (name.Length < 2) { Flash(pnlMsg, litMsg, "Your name needs at least 2 characters.", false); return; }

        AdminUserRepository.UpdateName(Me.UserID, name);
        UserInfo fresh = UserRepository.GetById(Me.UserID);
        if (fresh != null) AuthService.Refresh(fresh);       // the name is stored in the login cookie
        Log("Changed own name", "Admin", Me.UserID, name);
        Flash(pnlMsg, litMsg, "Your name was saved.", true);
    }
}
