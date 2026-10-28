using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

/// <summary>
/// Login cookie handling and "who is signed in?" helpers.
/// The encrypted login cookie stores:  UserID | Role | AdminLevel | FullName
/// </summary>
public static class AuthService
{
    public const int MaxFailedLogins = 5;
    public const int LockoutMinutes = 15;

    /// <summary>Creates the encrypted login cookie.</summary>
    public static void SignIn(UserInfo user, bool remember)
    {
        string name = (user.FullName ?? "").Replace("|", " ");
        string data = user.UserID + "|" + user.Role + "|" + (user.AdminLevel ?? "") + "|" + name;

        DateTime now = DateTime.Now;
        DateTime expires = remember ? now.AddDays(14) : now.AddHours(8);

        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
            1, user.Email, now, expires, remember, data, FormsAuthentication.FormsCookiePath);

        HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
        cookie.HttpOnly = true;
        if (remember) cookie.Expires = expires;
        HttpContext.Current.Response.Cookies.Add(cookie);
    }

    /// <summary>Re-issues the login cookie (for example after the member changes their name), keeping "remember me".</summary>
    public static void Refresh(UserInfo user)
    {
        bool remember = false;
        FormsIdentity identity = HttpContext.Current.User.Identity as FormsIdentity;
        if (identity != null) remember = identity.Ticket.IsPersistent;
        SignIn(user, remember);
    }

    public static void SignOut()
    {
        FormsAuthentication.SignOut();
        if (HttpContext.Current.Session != null) HttpContext.Current.Session.Abandon();
    }

    /// <summary>Called on every request (Global.asax): gives the signed-in user their roles.</summary>
    public static void AttachRoles(HttpContext context)
    {
        if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated) return;

        FormsIdentity identity = context.User.Identity as FormsIdentity;
        if (identity == null) return;

        string[] parts = identity.Ticket.UserData.Split('|');
        List<string> roles = new List<string>();
        if (parts.Length > 1 && parts[1].Length > 0) roles.Add(parts[1]);   // Member or Admin
        if (parts.Length > 2 && parts[2].Length > 0) roles.Add(parts[2]);   // Owner / SuperAdmin / Admin

        context.User = new GenericPrincipal(identity, roles.ToArray());
    }

    private static string[] Data()
    {
        HttpContext ctx = HttpContext.Current;
        if (ctx == null || ctx.User == null) return new string[0];
        FormsIdentity identity = ctx.User.Identity as FormsIdentity;
        if (identity == null) return new string[0];
        return identity.Ticket.UserData.Split('|');
    }

    public static bool IsSignedIn { get { return Data().Length >= 4; } }

    public static int CurrentUserId
    {
        get
        {
            string[] d = Data();
            int id;
            return (d.Length >= 1 && int.TryParse(d[0], out id)) ? id : 0;
        }
    }

    public static string CurrentRole { get { string[] d = Data(); return d.Length >= 2 ? d[1] : ""; } }
    public static string CurrentAdminLevel { get { string[] d = Data(); return d.Length >= 3 ? d[2] : ""; } }
    public static string CurrentName { get { string[] d = Data(); return d.Length >= 4 ? d[3] : ""; } }
    public static bool IsAdmin { get { return CurrentRole == "Admin"; } }

    /// <summary>Where a user lands after logging in.</summary>
    public static string HomeUrl(string role)
    {
        return role == "Admin" ? "~/Admin/Default.aspx" : "~/Member/Dashboard.aspx";
    }

    /// <summary>Only allows redirects back to our own site (blocks "open redirect" attacks).</summary>
    public static string SafeReturnUrl(string url, string fallback)
    {
        if (!string.IsNullOrEmpty(url) && url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\"))
            return url;
        return fallback;
    }
}
