using System;
using System.Web.UI;

/// <summary>Shared layout: header (changes when signed in), footer and page title.</summary>
public partial class SiteMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(Page.Title))
            Page.Title = "LexiLearn";
        else if (Page.Title.IndexOf("LexiLearn", StringComparison.OrdinalIgnoreCase) < 0)
            Page.Title = Page.Title + " | LexiLearn";

        bool signedIn = Request.IsAuthenticated && AuthService.IsSignedIn;
        phGuest.Visible = !signedIn;
        phUser.Visible = signedIn;

        if (signedIn)
        {
            litName.Text = Server.HtmlEncode(AuthService.CurrentName);
            lnkDashboard.HRef = ResolveUrl(AuthService.HomeUrl(AuthService.CurrentRole));
            lnkDashboard.InnerText = AuthService.IsAdmin ? "Admin area" : "My learning";

            try
            {
                if (!AuthService.IsAdmin)
                {
                    System.Data.DataRow info = ReminderRepository.GetClientInfo(AuthService.CurrentUserId);
                    if (info != null)
                    {
                        reminderData.Attributes["data-enabled"] = Convert.ToBoolean(info["ReminderEnabled"]) ? "1" : "0";
                        reminderData.Attributes["data-time"] = info["ReminderTime"] == DBNull.Value ? "" : ((TimeSpan)info["ReminderTime"]).ToString(@"hh\:mm");
                        reminderData.Attributes["data-practised"] = Convert.ToInt32(info["Practised"]) == 1 ? "1" : "0";
                        reminderData.Visible = true;
                    }
                }
            }
            catch (Exception)
            {
                // the pop-up reminder is optional; never stop a page because of it
            }

            try
            {
                int unread = NotificationRepository.CountUnread(AuthService.CurrentUserId);
                litBell.Text = unread > 0 ? " <span class=\"count\">" + (unread > 99 ? "99+" : unread.ToString()) + "</span>" : "";
            }
            catch (Exception)
            {
                // the bell must never stop a page from loading
            }
        }
    }

    /// <summary>Returns "active" when the current page is one of the given file names (highlights the menu link).</summary>
    protected string Active(params string[] pages)
    {
        string path = Request.Url.AbsolutePath;
        foreach (string page in pages)
        {
            if (path.EndsWith("/" + page, StringComparison.OrdinalIgnoreCase)) return "active";
        }
        return "";
    }

    /// <summary>Gives screen readers the "you are here" hint for the current menu link.</summary>
    protected string Current(params string[] pages)
    {
        return Active(pages).Length > 0 ? " aria-current=\"page\"" : "";
    }
}
