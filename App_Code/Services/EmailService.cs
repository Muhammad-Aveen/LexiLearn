using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Hosting;

/// <summary>
/// Sends emails through SMTP (for example Gmail). In DEMO MODE (Web.config DemoMode=true)
/// nothing is sent; the message is written to App_Data/mail-log.txt instead and the website shows the OTP on screen.
/// </summary>
public static class EmailService
{
    private static string Setting(string key)
    {
        return ConfigurationManager.AppSettings[key] ?? "";
    }

    public static bool IsDemoMode
    {
        get { return string.Equals(Setting("DemoMode"), "true", StringComparison.OrdinalIgnoreCase); }
    }

    public static bool Send(string toEmail, string subject, string htmlBody, out string error)
    {
        error = null;

        if (IsDemoMode)
        {
            WriteDemoLog(toEmail, subject, htmlBody);
            return true;
        }

        try
        {
            int port;
            if (!int.TryParse(Setting("SmtpPort"), out port)) port = 587;
            bool ssl = !string.Equals(Setting("SmtpSsl"), "false", StringComparison.OrdinalIgnoreCase);

            using (MailMessage msg = new MailMessage())
            {
                msg.From = new MailAddress(Setting("MailFrom"), Setting("MailFromName"));
                msg.To.Add(new MailAddress(toEmail));
                msg.Subject = subject;
                msg.Body = htmlBody;
                msg.IsBodyHtml = true;
                msg.SubjectEncoding = Encoding.UTF8;
                msg.BodyEncoding = Encoding.UTF8;

                using (SmtpClient client = new SmtpClient(Setting("SmtpHost"), port))
                {
                    client.EnableSsl = ssl;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential(Setting("SmtpUser"), Setting("SmtpPassword"));
                    client.Timeout = 20000;
                    client.Send(msg);
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            error = "We could not send the email. Check the SMTP settings in Web.config, or turn on DemoMode. (" + ex.Message + ")";
            return false;
        }
    }

    /// <summary>Sends the 6-digit verification code.</summary>
    public static bool SendOtp(string toEmail, string code, string purpose, out string error)
    {
        string heading = purpose == "Reset" ? "Reset your password" : "Verify your email";
        string intro = purpose == "Reset"
            ? "Use this code to reset your LexiLearn password."
            : "Welcome to LexiLearn! Use this code to finish creating your account.";
        string body =
            "<p style=\"margin:0 0 16px\">" + HttpUtility.HtmlEncode(intro) + "</p>" +
            "<p style=\"font-size:34px;font-weight:800;letter-spacing:8px;margin:0 0 16px;color:#1E1B4B\">" + HttpUtility.HtmlEncode(code) + "</p>" +
            "<p style=\"margin:0;color:#4B4777\">This code expires in " + OtpService.ExpiryMinutes +
            " minutes. If you did not ask for it, you can ignore this email.</p>";
        return Send(toEmail, "Your LexiLearn code: " + code, Wrap(heading, body), out error);
    }

    /// <summary>Wraps content in a simple branded email layout.</summary>
    public static string Wrap(string heading, string innerHtml)
    {
        return
            "<div style=\"background:#FAF8F4;padding:24px;font-family:Segoe UI,Arial,sans-serif;color:#1E1B4B\">" +
            "<div style=\"max-width:480px;margin:0 auto;background:#ffffff;border-radius:16px;padding:32px\">" +
            "<div style=\"font-size:22px;font-weight:800;margin-bottom:20px\">Lexi<span style=\"color:#E0502B\">Learn</span></div>" +
            "<h2 style=\"margin:0 0 12px;font-size:20px\">" + HttpUtility.HtmlEncode(heading) + "</h2>" +
            innerHtml +
            "</div></div>";
    }

    private static void WriteDemoLog(string to, string subject, string html)
    {
        try
        {
            string path = HostingEnvironment.MapPath("~/App_Data/mail-log.txt");
            string plain = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", " ");
            plain = System.Text.RegularExpressions.Regex.Replace(plain, "\\s+", " ");
            File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | To: " + to + " | " + subject + " | " + plain + Environment.NewLine);
        }
        catch (Exception)
        {
            // logging must never break the website
        }
    }
}
