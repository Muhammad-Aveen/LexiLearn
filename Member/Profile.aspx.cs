using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

/// <summary>Profile page: UPDATE the member's details and goals, and change the password.</summary>
public partial class Member_Profile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtConfirm.Attributes["data-match"] = txtNew.ClientID;
        if (IsPostBack) return;

        ddlLanguage.DataSource = LanguageRepository.GetActive();
        ddlLanguage.DataTextField = "LanguageName";
        ddlLanguage.DataValueField = "LanguageID";
        ddlLanguage.DataBind();
        ddlLanguage.Items.Insert(0, new ListItem("Choose a language", "0"));

        DataRow me = UserRepository.GetProfile(AuthService.CurrentUserId);
        if (me == null) { Response.Redirect("~/Account/Logout.aspx"); return; }

        txtName.Text = Convert.ToString(me["FullName"]);
        litEmail.Text = Server.HtmlEncode(Convert.ToString(me["Email"]));
        if (me["PreferredLanguageID"] != DBNull.Value && ddlLanguage.Items.FindByValue(Convert.ToString(me["PreferredLanguageID"])) != null)
            ddlLanguage.SelectedValue = Convert.ToString(me["PreferredLanguageID"]);
        if (ddlLevel.Items.FindByValue(Convert.ToString(me["CurrentLevel"])) != null) ddlLevel.SelectedValue = Convert.ToString(me["CurrentLevel"]);
        if (ddlGoal.Items.FindByValue(Convert.ToString(me["DailyGoal"])) != null) ddlGoal.SelectedValue = Convert.ToString(me["DailyGoal"]);
        chkReminder.Checked = Convert.ToBoolean(me["ReminderEnabled"]);
        chkLeaderboard.Checked = Convert.ToBoolean(me["ShowOnLeaderboard"]);
        txtTime.Text = me["ReminderTime"] == DBNull.Value ? "19:00" : ((TimeSpan)me["ReminderTime"]).ToString(@"hh\:mm");
    }

    protected void btnSaveProfile_Click(object sender, EventArgs e)
    {
        pnlMsg1.Visible = false;
        if (!Page.IsValid) return;

        string name = txtName.Text.Trim();
        int languageId, goal;
        if (name.Length < 2) { Show1("Your name needs at least 2 characters.", false); return; }
        if (!int.TryParse(ddlLanguage.SelectedValue, out languageId) || languageId <= 0) { Show1("Choose a language.", false); return; }
        if (!int.TryParse(ddlGoal.SelectedValue, out goal)) goal = 5;

        string level = ddlLevel.SelectedValue;
        if (level != "A1" && level != "A2" && level != "B1") level = "A1";

        TimeSpan? time = null;
        if (chkReminder.Checked)
        {
            TimeSpan parsed;
            if (!TimeSpan.TryParse(txtTime.Text, out parsed) || parsed < TimeSpan.Zero || parsed >= TimeSpan.FromHours(24))
            {
                Show1("Choose a valid reminder time, or untick the reminder.", false);
                return;
            }
            time = new TimeSpan(parsed.Hours, parsed.Minutes, 0);
        }

        int userId = AuthService.CurrentUserId;
        UserRepository.UpdateProfile(userId, name, languageId, level, goal, chkReminder.Checked, time, chkLeaderboard.Checked);

        // The name is stored in the login cookie, so refresh it to update the header straight away
        UserInfo user = UserRepository.GetById(userId);
        if (user != null) AuthService.Refresh(user);

        Show1("Your profile was saved.", true);
    }

    protected void btnChangePassword_Click(object sender, EventArgs e)
    {
        pnlMsg2.Visible = false;
        txtCurrent.CssClass = "";
        if (!Page.IsValid) return;

        if (!Regex.IsMatch(txtNew.Text, @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$")) { Show2("Use 8 to 64 characters with at least one letter and one number.", false); return; }
        if (txtNew.Text != txtConfirm.Text) { Show2("The two passwords do not match.", false); return; }

        string error = UserRepository.ChangePassword(AuthService.CurrentUserId, txtCurrent.Text, txtNew.Text);
        if (error != null) { txtCurrent.CssClass = "has-error"; Show2(error, false); return; }

        Show2("Your password was changed.", true);
    }

    /// <summary>Sends the member a sample of the daily reminder email (at most once a minute).</summary>
    protected void btnTestReminder_Click(object sender, EventArgs e)
    {
        object last = Session["TestReminderAt"];
        if (last != null && (DateTime.Now - (DateTime)last).TotalSeconds < 60)
        {
            Show3("Please wait a minute before sending another test.", false);
            return;
        }
        Session["TestReminderAt"] = DateTime.Now;

        int userId = AuthService.CurrentUserId;
        DataRow me = UserRepository.GetProfile(userId);
        if (me == null) return;
        StatsInfo stats = GamificationService.GetStats(userId);
        bool sent = ReminderService.SendDaily(Convert.ToString(me["Email"]), Convert.ToString(me["FullName"]), stats.CurrentStreak, "");
        Show3(sent
            ? (EmailService.IsDemoMode ? "Demo mode: the test email was written to App_Data/mail-log.txt instead of being sent." : "A test reminder was sent to " + Convert.ToString(me["Email"]) + ".")
            : "The test email could not be sent. Please try again later.", sent);
    }

    private void Show3(string text, bool ok)
    {
        pnlMsg3.CssClass = ok ? "alert alert-ok" : "alert alert-error";
        litMsg3.Text = Server.HtmlEncode(text);
        pnlMsg3.Visible = true;
    }

    private void Show1(string text, bool ok)
    {
        pnlMsg1.CssClass = ok ? "alert alert-ok" : "alert alert-error";
        litMsg1.Text = Server.HtmlEncode(text);
        pnlMsg1.Visible = true;
    }

    private void Show2(string text, bool ok)
    {
        pnlMsg2.CssClass = ok ? "alert alert-ok" : "alert alert-error";
        litMsg2.Text = Server.HtmlEncode(text);
        pnlMsg2.Visible = true;
    }
}
