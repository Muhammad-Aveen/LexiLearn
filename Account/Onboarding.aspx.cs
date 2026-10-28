using System;

/// <summary>First-time setup after verifying the email (UPDATE): level and reminder time.</summary>
public partial class Account_Onboarding : System.Web.UI.Page
{
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string level = rblLevel.SelectedValue;
        if (level != "A1" && level != "A2" && level != "B1") level = "A1";

        TimeSpan? time = null;
        if (chkReminder.Checked)
        {
            TimeSpan parsed;
            if (!TimeSpan.TryParse(txtTime.Text, out parsed) || parsed < TimeSpan.Zero || parsed >= TimeSpan.FromHours(24))
            {
                litMsg.Text = Server.HtmlEncode("Choose a valid reminder time, or untick the reminder.");
                pnlMsg.Visible = true;
                return;
            }
            time = new TimeSpan(parsed.Hours, parsed.Minutes, 0);
        }

        UserRepository.SaveOnboarding(AuthService.CurrentUserId, level, chkReminder.Checked, time);
        Response.Redirect("~/Member/Dashboard.aspx");
    }
}
