using System;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Base class for every page in the Admin folder.
/// Web.config already limits /Admin to the Admin role, but the login cookie can be hours old.
/// So on every admin request this class asks the DATABASE again: is this person still an active admin?
/// (If an admin is removed or suspended, they lose access immediately.) It also forces a password change
/// for new admins who still have the temporary password.
/// </summary>
public abstract class AdminPage : Page
{
    /// <summary>The signed-in admin, loaded fresh from the database.</summary>
    protected UserInfo Me;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        Me = UserRepository.GetById(AuthService.CurrentUserId);
        if (Me == null || Me.Role != "Admin" || Me.Status != "Active")
        {
            AuthService.SignOut();
            Response.Redirect("~/Account/Login.aspx");
            return;
        }
        if (Me.MustChangePassword)
        {
            Response.Redirect("~/Account/ChangePassword.aspx?forced=1");
        }
    }

    /// <summary>Owner, SuperAdmin or Admin.</summary>
    protected string Level
    {
        get { return string.IsNullOrEmpty(Me.AdminLevel) ? AdminTeamService.Admin : Me.AdminLevel; }
    }

    /// <summary>Writes one line in the activity log.</summary>
    protected void Log(string action, string entityType, int? entityId, string details)
    {
        AdminLog.Add(Me.UserID, Me.FullName, action, entityType, entityId, details);
    }

    /// <summary>Shows a green or red message box.</summary>
    protected static void Flash(Panel panel, Literal text, string message, bool ok)
    {
        panel.CssClass = ok ? "alert alert-ok" : "alert alert-error";
        text.Text = System.Web.HttpUtility.HtmlEncode(message);
        panel.Visible = true;
    }

    protected static int ToInt(string text)
    {
        int n;
        return int.TryParse(text, out n) ? n : 0;
    }

    protected static long ToLong(string text)
    {
        long n;
        return long.TryParse(text, out n) ? n : 0;
    }

    public const string ConflictText =
        "Someone else saved changes to this record after you opened it. Cancel, then open it again to see their version before you edit.";
}
