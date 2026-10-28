using System;
using System.Configuration;
using System.Data;
using System.Threading;
using System.Web;

/// <summary>What one run of the reminder engine did.</summary>
public class ReminderRun
{
    public int DailySent;
    public int StreakSent;
    public int Failed;
    public string Summary
    {
        get
        {
            return "Daily reminders sent: " + DailySent + ". Streak reminders sent: " + StreakSent +
                   (Failed > 0 ? ". Could not send: " + Failed : "") + ".";
        }
    }
}

/// <summary>
/// Reminders. A timer starts with the website and wakes up once a minute:
///  1. Daily reminder: at the time a member chose, if they have not practised yet today (email + notification).
///  2. Streak at risk: between 6 pm and 11 pm, if a member with a streak of 2+ days has not practised today.
/// Members can switch reminders off in their profile. The timer only runs while the website is running.
/// </summary>
public static class ReminderService
{
    public const string StreakTitle = "Your streak is at risk";
    public const string DailyTitle = "Time to practise";

    /// <summary>Set from the first request, so emails can contain a link to the site.</summary>
    public static string BaseUrl;

    public static DateTime? LastRun;
    public static string LastResult = "The reminder timer has not run yet.";
    public static bool IsRunning { get { return timer != null; } }

    private static Timer timer;
    private static readonly object gate = new object();
    private static int busy;

    public static void Start()
    {
        lock (gate)
        {
            if (timer != null) return;
            timer = new Timer(Tick, null, TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(1));
        }
    }

    public static void Stop()
    {
        lock (gate)
        {
            if (timer != null) { timer.Dispose(); timer = null; }
        }
    }

    public static void RememberBaseUrl(HttpContext context)
    {
        if (BaseUrl != null || context == null || context.Request == null) return;
        try
        {
            BaseUrl = context.Request.Url.GetLeftPart(UriPartial.Authority) + context.Request.ApplicationPath.TrimEnd('/');
        }
        catch (Exception) { }
    }

    private static void Tick(object state)
    {
        try { Run(false); }
        catch (Exception ex)
        {
            LastResult = "Error: " + ex.Message;
            ErrorLog.Write(ex);
        }
    }

    /// <summary>Runs the checks once. force = true ignores the time of day and the "already sent today" rules (admin "send now").</summary>
    public static ReminderRun Run(bool force)
    {
        ReminderRun result = new ReminderRun();
        if (Interlocked.CompareExchange(ref busy, 1, 0) != 0) return result;   // another run is already going
        try
        {
            DateTime now = DateTime.Now;

            foreach (DataRow r in ReminderRepository.GetDailyCandidates(now, force).Rows)
            {
                int userId = Convert.ToInt32(r["UserID"]);
                string language = r["LanguageName"] == DBNull.Value ? "" : Convert.ToString(r["LanguageName"]);
                if (SendDaily(Convert.ToString(r["Email"]), Convert.ToString(r["FullName"]), Convert.ToInt32(r["Streak"]), language))
                {
                    NotificationRepository.Add(userId, DailyTitle, "Your daily practice is waiting. Five minutes is enough.", "~/Member/Dashboard.aspx");
                    ReminderRepository.MarkDailySent(userId, now);
                    result.DailySent++;
                }
                else result.Failed++;
            }

            foreach (DataRow r in ReminderRepository.GetStreakCandidates(now, force, StreakTitle).Rows)
            {
                int userId = Convert.ToInt32(r["UserID"]);
                int streak = Convert.ToInt32(r["Streak"]);
                if (SendStreak(Convert.ToString(r["Email"]), Convert.ToString(r["FullName"]), streak))
                {
                    NotificationRepository.Add(userId, StreakTitle, "Your " + streak + "-day streak ends tonight. One quick activity keeps it alive.", "~/Member/Flashcards.aspx");
                    result.StreakSent++;
                }
                else result.Failed++;
            }

            LastRun = now;
            LastResult = result.Summary;
        }
        finally
        {
            Interlocked.Exchange(ref busy, 0);
        }
        return result;
    }

    // ---------------- emails ----------------
    private static string SiteLink(string path)
    {
        string baseUrl = (ConfigurationManager.AppSettings["SiteUrl"] ?? "").Trim().TrimEnd('/');
        if (baseUrl.Length == 0) baseUrl = BaseUrl ?? "http://localhost";
        return baseUrl + path;
    }

    private static string FirstName(string fullName)
    {
        string name = (fullName ?? "").Trim();
        int space = name.IndexOf(' ');
        return HttpUtility.HtmlEncode(space > 0 ? name.Substring(0, space) : (name.Length > 0 ? name : "there"));
    }

    private static string Button(string href, string text)
    {
        return "<p style=\"margin:18px 0\"><a href=\"" + HttpUtility.HtmlAttributeEncode(href) +
               "\" style=\"background:#C93A17;color:#ffffff;padding:12px 24px;border-radius:999px;text-decoration:none;font-weight:700\">" +
               HttpUtility.HtmlEncode(text) + "</a></p>";
    }

    private static string Footer()
    {
        return "<p style=\"margin:18px 0 0;color:#4B4777;font-size:13px\">You get this because daily reminders are on. " +
               "<a href=\"" + HttpUtility.HtmlAttributeEncode(SiteLink("/Member/Profile.aspx")) + "\">Turn them off in your profile</a>.</p>";
    }

    /// <summary>The daily "time to practise" email.</summary>
    public static bool SendDaily(string email, string fullName, int streak, string language)
    {
        string what = language.Length > 0 ? " " + HttpUtility.HtmlEncode(language) : "";
        string streakLine = streak > 0
            ? "<p style=\"margin:0 0 6px\">You are on a <strong>" + streak + "-day streak</strong>. Keep it going!</p>"
            : "<p style=\"margin:0 0 6px\">Today is a great day to start a new streak.</p>";
        string body =
            "<p style=\"margin:0 0 12px\">Hi " + FirstName(fullName) + ", you have not practised yet today.</p>" + streakLine +
            "<p style=\"margin:0\">Five minutes of" + what + " is enough: review a few flashcards or play a quick game.</p>" +
            Button(SiteLink("/Member/Dashboard.aspx"), "Start practising") + Footer();
        string error;
        return EmailService.Send(email, "Your daily LexiLearn practice is waiting", EmailService.Wrap("Time to practise", body), out error);
    }

    /// <summary>The "your streak ends tonight" email.</summary>
    public static bool SendStreak(string email, string fullName, int streak)
    {
        string body =
            "<p style=\"margin:0 0 12px\">Hi " + FirstName(fullName) + ", your <strong>" + streak + "-day streak</strong> ends at midnight.</p>" +
            "<p style=\"margin:0\">One quick activity today keeps it alive. A single flashcard session is enough.</p>" +
            Button(SiteLink("/Member/Flashcards.aspx"), "Save my streak") + Footer();
        string error;
        return EmailService.Send(email, "Your " + streak + "-day streak ends tonight", EmailService.Wrap("Your streak is at risk", body), out error);
    }
}
