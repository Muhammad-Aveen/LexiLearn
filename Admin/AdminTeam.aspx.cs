using System;
using System.Data;
using System.Web.UI.WebControls;

/// <summary>
/// Admin team: invite admins by email, resend or revoke invitations, and manage admin levels.
/// Every action re-reads the people involved from the database and checks AdminTeamService, so the rules
/// (Owner untouchable, only Owner makes Super Admins, Super Admins remove only regular admins) cannot be bypassed
/// by editing the page or typing a request by hand.
/// </summary>
public partial class Admin_AdminTeam : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindAll();
    }

    private void BindAll()
    {
        rptAdmins.DataSource = AdminUserRepository.GetAdmins();
        rptAdmins.DataBind();
        DataTable invites = AdminUserRepository.GetInvitations();
        rptInvites.DataSource = invites;
        rptInvites.DataBind();
        pnlNoInvites.Visible = invites.Rows.Count == 0;
    }

    protected void btnAdd_Click(object sender, EventArgs e) { txtEmail.Text = ""; pnlInvite.Visible = true; pnlDemoLink.Visible = false; }
    protected void btnCancel_Click(object sender, EventArgs e) { pnlInvite.Visible = false; }

    private string AcceptUrlBase()
    {
        return Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/Account/AcceptInvite.aspx") + "?token=";
    }

    protected void btnInvite_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string email = UserRepository.NormalizeEmail(txtEmail.Text);
        InviteResult result = AdminTeamService.Invite(Me, email, AcceptUrlBase());
        ShowInviteResult(result, email, "Invited admin");
        if (result.Ok) pnlInvite.Visible = false;
        BindAll();
    }

    private void ShowInviteResult(InviteResult result, string email, string logAction)
    {
        if (!result.Ok) { Flash(pnlMsg, litMsg, result.Error, false); return; }
        Log(logAction, "Invitation", null, email);
        Flash(pnlMsg, litMsg, EmailService.IsDemoMode ? "Invitation created for " + email + "." : "Invitation sent to " + email + ". It is valid for " + AdminTeamService.InviteHours + " hours.", true);
        if (result.Link != null)
        {
            litLink.Text = "<a href=\"" + System.Web.HttpUtility.HtmlAttributeEncode(result.Link) + "\">" + System.Web.HttpUtility.HtmlEncode(result.Link) + "</a>";
            pnlDemoLink.Visible = true;
        }
    }

    protected void rptInvites_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = ToInt(Convert.ToString(e.CommandArgument));
        DataRow inv = AdminUserRepository.GetInvitation(id);
        if (inv == null) { BindAll(); return; }
        string email = Convert.ToString(inv["Email"]);

        if (e.CommandName == "resend")
        {
            ShowInviteResult(AdminTeamService.Resend(Me, id, AcceptUrlBase()), email, "Resent admin invitation");
        }
        else if (e.CommandName == "revoke")
        {
            AdminUserRepository.SetInvitationStatus(id, "Revoked");
            Log("Revoked admin invitation", "Invitation", id, email);
            Flash(pnlMsg, litMsg, "Invitation cancelled.", true);
        }
        BindAll();
    }

    protected void rptAdmins_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        pnlDemoLink.Visible = false;
        int id = ToInt(Convert.ToString(e.CommandArgument));
        UserInfo target = UserRepository.GetById(id);
        UserInfo actor = UserRepository.GetById(Me.UserID);      // fresh copy of who is acting
        if (target == null) { BindAll(); return; }

        string cmd = e.CommandName;
        bool allowed;
        if (cmd == "makesuper" || cmd == "removesuper") allowed = AdminTeamService.CanChangeSuper(actor, target);
        else allowed = AdminTeamService.CanManage(actor, target);

        if (!allowed)
        {
            Flash(pnlMsg, litMsg, "You do not have permission to do that.", false);
            Log("Blocked: " + cmd, "Admin", id, "No permission (" + target.Email + ")");
            BindAll();
            return;
        }

        if (cmd == "makesuper")
        {
            AdminUserRepository.SetAdminLevel(id, AdminTeamService.Super);
            NotificationRepository.Add(id, "You are now a Super Admin", "The Owner made you a Super Admin. You can now remove regular admins.", "~/Admin/AdminTeam.aspx");
            Log("Made Super Admin", "Admin", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is now a Super Admin.", true);
        }
        else if (cmd == "removesuper")
        {
            AdminUserRepository.SetAdminLevel(id, AdminTeamService.Admin);
            NotificationRepository.Add(id, "Super Admin role removed", "You are a regular admin again.", "~/Admin/AdminTeam.aspx");
            Log("Removed Super Admin", "Admin", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is a regular admin again.", true);
        }
        else if (cmd == "suspend")
        {
            AdminUserRepository.SetStatus(id, "Suspended");
            Log("Suspended admin", "Admin", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is suspended.", true);
        }
        else if (cmd == "activate")
        {
            AdminUserRepository.SetStatus(id, "Active");
            Log("Activated admin", "Admin", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is active again.", true);
        }
        else if (cmd == "remove")
        {
            AdminUserRepository.RemoveAdminRights(id);
            Log("Removed admin", "Admin", id, target.Email);
            Flash(pnlMsg, litMsg, target.FullName + " is no longer an admin. They keep a normal member account.", true);
        }
        BindAll();
    }

    // ---- which buttons to show on each row (the server checks again when a button is pressed) ----
    private static UserInfo Target(object item)
    {
        DataRowView r = (DataRowView)item;
        UserInfo u = new UserInfo();
        u.UserID = Convert.ToInt32(r["UserID"]);
        u.Role = "Admin";
        u.AdminLevel = r["AdminLevel"] == DBNull.Value ? AdminTeamService.Admin : Convert.ToString(r["AdminLevel"]);
        return u;
    }

    protected bool CanManageRow(object item) { return AdminTeamService.CanManage(Me, Target(item)); }
    protected bool CanMakeSuper(object item) { UserInfo t = Target(item); return t.AdminLevel == AdminTeamService.Admin && AdminTeamService.CanChangeSuper(Me, t); }
    protected bool CanRemoveSuper(object item) { UserInfo t = Target(item); return t.AdminLevel == AdminTeamService.Super && AdminTeamService.CanChangeSuper(Me, t); }

    protected string LevelClass(object level)
    {
        string l = Convert.ToString(level);
        return l == AdminTeamService.Owner ? "pill-owner" : (l == AdminTeamService.Super ? "pill-super" : "");
    }

    protected string InviteClass(object status)
    {
        string s = Convert.ToString(status);
        return s == "Accepted" ? "pill-ok" : (s == "Pending" ? "pill-draft" : "pill-bad");
    }
}
