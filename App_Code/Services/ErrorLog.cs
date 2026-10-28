using System;
using System.IO;
using System.Web;
using System.Web.Hosting;

/// <summary>Writes unexpected errors to App_Data/error-log.txt so they can be read later (and sent to a developer).</summary>
public static class ErrorLog
{
    public static void Write(Exception ex)
    {
        if (ex == null) return;
        try
        {
            string text = ex.ToString();
            if (text.Length > 3000) text = text.Substring(0, 3000);
            string url = "";
            if (HttpContext.Current != null && HttpContext.Current.Request != null) url = HttpContext.Current.Request.Url.AbsolutePath;
            File.AppendAllText(HostingEnvironment.MapPath("~/App_Data/error-log.txt"),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + url + Environment.NewLine + text + Environment.NewLine + new string('-', 60) + Environment.NewLine);
        }
        catch (Exception)
        {
            // logging must never cause another error
        }
    }
}
