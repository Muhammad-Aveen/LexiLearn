using System;
using System.Data;
using System.IO;
using System.Web.Hosting;

/// <summary>Admin: see how the reminder system is doing, send yourself a test email, or run the reminders right now.</summary>
public partial class Admin_Reminders : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindAll();
    }

    private void BindAll()
    {
        DataRow s = ReminderRepository.GetStats(ReminderService.StreakTitle);
        litEnabled.Text = Convert.ToString(s["Enabled"]);
        litPractised.Text = Convert.ToString(s["PractisedToday"]);
        litDaily.Text = Convert.ToString(s["DailySentToday"]);
        litStreak.Text = Convert.ToString(s["StreakSentToday"]);
        litTimer.Text = ReminderService.IsRunning ? "Running" : "Stopped";
        litLast.Text = ReminderService.LastRun.HasValue
            ? "Last check " + ContentHelper.TimeAgo(ReminderService.LastRun.Value) + ". " + Server.HtmlEncode(ReminderService.LastResult)
            : "No check yet. It runs 30 seconds after the site starts.";

        pnlDemo.Visible = EmailService.IsDemoMode;
        pnlLog.Visible = false;
        if (EmailService.IsDemoMode)
        {
            try
            {
                string path = HostingEnvironment.MapPath("~/App_Data/mail-log.txt");
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    int from = Math.Max(0, lines.Length - 8);
                    string text = string.Join(Environment.NewLine, lines, from, lines.Length - from);
                    litLog.Text = Server.HtmlEncode(text);
                    pnlLog.Visible = true;
                }
            }
            catch (Exception) { }
        }
    }

    protected void btnTest_Click(object sender, EventArgs e)
    {
        bool sent = ReminderService.SendDaily(Me.Email, Me.FullName, 0, "");
        Log("Sent test reminder email", "Reminders", null, Me.Email);
        Flash(pnlMsg, litMsg, sent
            ? (EmailService.IsDemoMode ? "Demo mode: the test email was written to the log below." : "A test reminder was emailed to " + Me.Email + ".")
            : "The test email could not be sent. Check the SMTP settings in Web.config.", sent);
        BindAll();
    }

    protected void btnRun_Click(object sender, EventArgs e)
    {
        ReminderRun run = ReminderService.Run(true);
        Log("Ran reminders now", "Reminders", null, run.Summary);
        Flash(pnlMsg, litMsg, run.Summary, true);
        BindAll();
    }
}
