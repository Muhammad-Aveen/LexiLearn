using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

public class InviteResult
{
    public bool Ok;
    public string Error;
    public string Link;       // only filled in demo mode (nothing was emailed)
}

public class AcceptResult
{
    public bool Ok;
    public string Error;
    public string Email;
    public bool Upgraded;      // true when an existing member was made an admin (keeps their password)
    public string TempPassword; // only filled in demo mode
}

/// <summary>
/// The rules for the admin team, in one place:
///   Owner       - you. Can never be removed, suspended or demoted by anyone. Is the only one who can make Super Admins.
///   Super Admin - can remove or suspend regular Admins, but not other Super Admins and not the Owner.
///   Admin       - edits content, members and the forum. Can invite new admins but cannot remove other admins.
/// These checks run on the SERVER every time, so hiding a button is never the only protection.
/// </summary>
public static class AdminTeamService
{
    public const string Owner = "Owner";
    public const string Super = "SuperAdmin";
    public const string Admin = "Admin";
    public const int InviteHours = 48;

    public static string LevelName(string level)
    {
        if (level == Owner) return "Owner";
        if (level == Super) return "Super Admin";
        return "Admin";
    }

    private static string Level(UserInfo u) { return string.IsNullOrEmpty(u.AdminLevel) ? Admin : u.AdminLevel; }

    /// <summary>Remove admin rights, or suspend, another admin.</summary>
    public static bool CanManage(UserInfo actor, UserInfo target)
    {
        if (actor == null || target == null || !target.IsAdmin) return false;
        if (actor.UserID == target.UserID) return false;       // nobody acts on themselves
        if (Level(target) == Owner) return false;              // the Owner is untouchable
        if (Level(actor) == Owner) return true;
        if (Level(actor) == Super) return Level(target) == Admin;
        return false;
    }

    /// <summary>Only the Owner can make or remove Super Admins.</summary>
    public static bool CanChangeSuper(UserInfo actor, UserInfo target)
    {
        if (actor == null || target == null || !target.IsAdmin) return false;
        return Level(actor) == Owner && Level(target) != Owner && actor.UserID != target.UserID;
    }

    // ---------------- invitations ----------------
    public static string NewToken()
    {
        byte[] bytes = new byte[24];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider()) { rng.GetBytes(bytes); }
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public static string HashToken(string token)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(token ?? ""));
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
            return sb.ToString();
        }
    }

    /// <summary>Creates an invitation and emails the accept link. acceptUrlBase ends with "token=".</summary>
    public static InviteResult Invite(UserInfo actor, string email, string acceptUrlBase)
    {
        InviteResult result = new InviteResult();
        email = UserRepository.NormalizeEmail(email);
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { result.Error = "Enter a valid email address."; return result; }

        UserInfo existing = UserRepository.GetByEmail(email);
        if (existing != null && existing.IsAdmin) { result.Error = "That person is already an admin."; return result; }

        AdminUserRepository.RevokePendingFor(email);
        string token = NewToken();
        int id = AdminUserRepository.CreateInvitation(email, HashToken(token), actor.UserID, DateTime.Now.AddHours(InviteHours));
        return SendInvitation(actor, email, token, acceptUrlBase, id);
    }

    /// <summary>Makes a fresh link for a pending or expired invitation (old links stop working).</summary>
    public static InviteResult Resend(UserInfo actor, int invitationId, string acceptUrlBase)
    {
        InviteResult result = new InviteResult();
        DataRow inv = AdminUserRepository.GetInvitation(invitationId);
        if (inv == null || Convert.ToString(inv["Status"]) == "Accepted") { result.Error = "That invitation cannot be sent again."; return result; }
        string email = Convert.ToString(inv["Email"]);
        UserInfo existing = UserRepository.GetByEmail(email);
        if (existing != null && existing.IsAdmin) { result.Error = "That person is already an admin."; return result; }

        string token = NewToken();
        AdminUserRepository.ReplaceToken(invitationId, HashToken(token), DateTime.Now.AddHours(InviteHours));
        return SendInvitation(actor, email, token, acceptUrlBase, invitationId);
    }

    private static InviteResult SendInvitation(UserInfo actor, string email, string token, string acceptUrlBase, int invitationId)
    {
        InviteResult result = new InviteResult();
        string link = acceptUrlBase + token;
        string body =
            "<p style=\"margin:0 0 14px\">" + HttpUtility.HtmlEncode(actor.FullName) + " invited you to help run LexiLearn as an <strong>admin</strong>.</p>" +
            "<p style=\"margin:0 0 18px\"><a href=\"" + HttpUtility.HtmlAttributeEncode(link) + "\" style=\"background:#C93A17;color:#ffffff;padding:12px 22px;border-radius:999px;text-decoration:none;font-weight:700\">Accept the invitation</a></p>" +
            "<p style=\"margin:0 0 8px;color:#4B4777\">When you accept, your admin account is created and we email you a temporary password. This link works once and expires in " + InviteHours + " hours.</p>" +
            "<p style=\"margin:0;color:#4B4777;font-size:13px\">Button not working? Copy this address into your browser:<br />" + HttpUtility.HtmlEncode(link) + "</p>";

        string error;
        if (!EmailService.Send(email, "You are invited to be a LexiLearn admin", EmailService.Wrap("You are invited", body), out error))
        {
            AdminUserRepository.SetInvitationStatus(invitationId, "Revoked");
            result.Error = error;
            return result;
        }
        result.Ok = true;
        if (EmailService.IsDemoMode) result.Link = link;
        return result;
    }

    /// <summary>Checks an invitation link WITHOUT using it. Returns the invited email, or null with an error message.</summary>
    public static string Peek(string token, out string error)
    {
        error = null;
        DataRow inv = string.IsNullOrEmpty(token) ? null : AdminUserRepository.FindInvitation(HashToken(token));
        if (inv == null) { error = "This invitation link is not valid."; return null; }
        string status = Convert.ToString(inv["Status"]);
        if (status == "Accepted") { error = "This invitation was already used. You can log in now."; return null; }
        if (status != "Pending") { error = "This invitation is no longer valid. Ask an admin to send a new one."; return null; }
        if (Convert.ToDateTime(inv["ExpiresAt"]) < DateTime.Now) { error = "This invitation has expired. Ask an admin to send a new one."; return null; }
        return Convert.ToString(inv["Email"]);
    }

    /// <summary>
    /// The invited person pressed Accept. New people get a new account with a random password that is emailed to them;
    /// existing members are upgraded and keep their own password.
    /// </summary>
    public static AcceptResult Accept(string token)
    {
        AcceptResult result = new AcceptResult();
        DataRow inv = string.IsNullOrEmpty(token) ? null : AdminUserRepository.FindInvitation(HashToken(token));
        if (inv == null) { result.Error = "This invitation link is not valid."; return result; }

        int invitationId = Convert.ToInt32(inv["InvitationID"]);
        string status = Convert.ToString(inv["Status"]);
        if (status != "Pending") { result.Error = status == "Accepted" ? "This invitation was already used." : "This invitation is no longer valid. Ask an admin to send a new one."; return result; }
        if (Convert.ToDateTime(inv["ExpiresAt"]) < DateTime.Now)
        {
            AdminUserRepository.SetInvitationStatus(invitationId, "Expired");
            result.Error = "This invitation has expired. Ask an admin to send a new one.";
            return result;
        }

        string email = Convert.ToString(inv["Email"]);
        result.Email = email;
        int inviterId = inv["InvitedBy"] == DBNull.Value ? 0 : Convert.ToInt32(inv["InvitedBy"]);
        UserInfo existing = UserRepository.GetByEmail(email);
        int userId;
        string name;

        if (existing != null)
        {
            if (existing.IsAdmin) { result.Error = "This email is already an admin account."; return result; }
            AdminUserRepository.PromoteToAdmin(existing.UserID);
            userId = existing.UserID;
            name = existing.FullName;
            result.Upgraded = true;

            string mailError;
            string upgradeBody = "<p style=\"margin:0\">Your LexiLearn account <strong>" + HttpUtility.HtmlEncode(email) + "</strong> is now an admin account. Log in with your usual password to open the admin area.</p>";
            EmailService.Send(email, "You are now a LexiLearn admin", EmailService.Wrap("Welcome to the admin team", upgradeBody), out mailError);
        }
        else
        {
            string temp = PasswordHasher.RandomPassword(14);
            name = NameFromEmail(email);

            // Email the password FIRST: if the email cannot be sent, nothing is created and the invitation stays usable
            string mailError;
            string body =
                "<p style=\"margin:0 0 14px\">Your admin account is ready.</p>" +
                "<p style=\"margin:0 0 4px\">Email: <strong>" + HttpUtility.HtmlEncode(email) + "</strong></p>" +
                "<p style=\"margin:0 0 14px\">Temporary password: <strong style=\"font-family:Consolas,monospace;font-size:18px\">" + HttpUtility.HtmlEncode(temp) + "</strong></p>" +
                "<p style=\"margin:0;color:#4B4777\">Log in and you will be asked to choose your own password straight away. Delete this email afterwards.</p>";
            if (!EmailService.Send(email, "Your LexiLearn admin password", EmailService.Wrap("Your admin account", body), out mailError))
            {
                result.Error = mailError;
                return result;
            }
            userId = AdminUserRepository.CreateAdminAccount(name, email, PasswordHasher.Hash(temp));
            if (EmailService.IsDemoMode) result.TempPassword = temp;
        }

        AdminUserRepository.SetInvitationStatus(invitationId, "Accepted");
        if (inviterId > 0)
            NotificationRepository.Add(inviterId, "Admin invitation accepted", name + " (" + email + ") accepted your invitation and is now an admin.", "~/Admin/AdminTeam.aspx");
        AdminLog.Add(userId, name, "Accepted admin invitation", "Admin", userId, email);

        result.Ok = true;
        return result;
    }

    /// <summary>"john.doe@x.com" becomes "John Doe".</summary>
    public static string NameFromEmail(string email)
    {
        string local = email.Contains("@") ? email.Substring(0, email.IndexOf('@')) : email;
        string[] words = Regex.Split(local.Replace('_', ' ').Replace('.', ' ').Replace('-', ' '), @"\s+");
        StringBuilder sb = new StringBuilder();
        foreach (string w in words)
        {
            if (w.Length == 0) continue;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(char.ToUpperInvariant(w[0])).Append(w.Substring(1));
        }
        string name = sb.ToString();
        return name.Length >= 2 ? name : "New Admin";
    }
}
