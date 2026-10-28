using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>Small helpers used by the lesson and course pages.</summary>
public static class ContentHelper
{
    /// <summary>Percentage (0-100) from two numbers that may come straight from a data row.</summary>
    public static int Percent(object done, object total)
    {
        int d = Convert.ToInt32(done);
        int t = Convert.ToInt32(total);
        if (t <= 0) return 0;
        int p = (int)Math.Round(d * 100.0 / t);
        return p < 0 ? 0 : (p > 100 ? 100 : p);
    }

    /// <summary>
    /// Turns a YouTube link (watch?v=..., youtu.be/..., /embed/...) into a safe embedded player.
    /// Any other address returns an empty string, so only YouTube can ever be embedded.
    /// </summary>
    public static string YouTubeEmbed(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        Uri uri;
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri)) return "";

        string host = uri.Host.ToLowerInvariant();
        string id = null;
        if (host == "youtu.be")
        {
            id = uri.AbsolutePath.Trim('/');
        }
        else if (host == "youtube.com" || host == "www.youtube.com" || host == "m.youtube.com")
        {
            if (uri.AbsolutePath.StartsWith("/embed/", StringComparison.OrdinalIgnoreCase))
                id = uri.AbsolutePath.Substring(7).Trim('/');
            else
                id = HttpUtility.ParseQueryString(uri.Query)["v"];
        }

        if (id == null || !Regex.IsMatch(id, "^[A-Za-z0-9_-]{11}$")) return "";
        return "<div class=\"video\"><iframe src=\"https://www.youtube-nocookie.com/embed/" + id +
               "\" title=\"Lesson video\" loading=\"lazy\" allowfullscreen></iframe></div>";
    }

    /// <summary>Returns a safe address for an audio file ("~/..." or http/https), otherwise an empty string.</summary>
    public static string SafeMediaUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        url = url.Trim();
        if (url.StartsWith("~/")) return VirtualPathUtility.ToAbsolute(url);
        if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) return url;
        return "";
    }

    /// <summary>"ms-MY" becomes "ms". Used to pick greetings in the learner's language.</summary>
    public static string ShortCode(string languageCode)
    {
        if (string.IsNullOrEmpty(languageCode)) return "en";
        int dash = languageCode.IndexOf('-');
        return (dash > 0 ? languageCode.Substring(0, dash) : languageCode).ToLowerInvariant();
    }

    /// <summary>Time-of-day greeting in the learner's chosen language.</summary>
    public static string Greeting(string languageCode, int hour)
    {
        switch (ShortCode(languageCode))
        {
            case "ms":
                if (hour < 12) return "Selamat pagi";
                if (hour < 15) return "Selamat tengah hari";
                if (hour < 19) return "Selamat petang";
                return "Selamat malam";
            case "zh":
                if (hour < 12) return "\u65E9\u4E0A\u597D";
                if (hour < 18) return "\u4E0B\u5348\u597D";
                return "\u665A\u4E0A\u597D";
            case "ja":
                if (hour < 11) return "\u304A\u306F\u3088\u3046\u3054\u3056\u3044\u307E\u3059";
                if (hour < 18) return "\u3053\u3093\u306B\u3061\u306F";
                return "\u3053\u3093\u3070\u3093\u306F";
            default:
                if (hour < 12) return "Good morning";
                if (hour < 18) return "Good afternoon";
                return "Good evening";
        }
    }

    /// <summary>A short word to practise on the Languages page (empty if the language is not one we know).</summary>
    public static string SampleWord(string languageCode)
    {
        switch (ShortCode(languageCode))
        {
            case "en": return "Hello";
            case "ms": return "Selamat datang";
            case "zh": return "\u4F60\u597D";
            case "ja": return "\u3053\u3093\u306B\u3061\u306F";
            default: return "";
        }
    }

    /// <summary>The example sentence block of a vocabulary card (with its translation and a "hear it" button).</summary>
    public static string ExampleHtml(object dataItem, string languageCode, string noteId)
    {
        DataRowView row = (DataRowView)dataItem;
        string sentence = row["ExampleSentence"] as string;
        if (string.IsNullOrEmpty(sentence)) return "";
        string translation = row["ExampleTranslation"] as string;

        string html = "<div class=\"ex\"><strong>" + HttpUtility.HtmlEncode(sentence) + "</strong>";
        if (!string.IsNullOrEmpty(translation)) html += HttpUtility.HtmlEncode(translation);
        html += "<br /><button type=\"button\" class=\"btn-link\" data-speak=\"" + HttpUtility.HtmlAttributeEncode(sentence) +
                "\" data-lang=\"" + HttpUtility.HtmlAttributeEncode(languageCode) +
                "\" data-note=\"" + HttpUtility.HtmlAttributeEncode(noteId) + "\">Hear the sentence</button></div>";
        return html;
    }

    /// <summary>An audio player when the word has its own recording; otherwise nothing (the Listen button uses speech).</summary>
    public static string AudioHtml(object dataItem)
    {
        DataRowView row = (DataRowView)dataItem;
        string url = SafeMediaUrl(row["AudioURL"] as string);
        if (url.Length == 0) return "";
        return "<audio controls preload=\"none\" src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\"></audio>";
    }

    /// <summary>"Muhammad Aveen" becomes "Muhammad A." so full names are not shown to other members.</summary>
    public static string DisplayName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "Learner";
        string[] parts = fullName.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) return parts[0];
        return parts[0] + " " + char.ToUpperInvariant(parts[parts.Length - 1][0]) + ".";
    }

    /// <summary>
    /// A basic safety filter for lesson HTML written by admins: removes scripts, frames, styles, forms,
    /// inline event handlers (onclick=...) and javascript: links, but keeps normal formatting such as p, ul, strong and em.
    /// </summary>
    public static string SanitizeHtml(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";
        string s = Regex.Replace(html, @"<(script|style|iframe|object|embed|link|meta|form|base)\b[^>]*>.*?</\1\s*>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        s = Regex.Replace(s, @"<(script|style|iframe|object|embed|link|meta|form|base)\b[^>]*/?>", "", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"\son\w+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", "", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"(href|src)\s*=\s*([""']?)\s*javascript:[^""'>\s]*\2", "$1=\"#\"", RegexOptions.IgnoreCase);
        return s;
    }

    /// <summary>"5 min ago", "2 h ago", "yesterday", or a date.</summary>
    public static string TimeAgo(object when)
    {
        if (when == null || when == DBNull.Value) return "";
        DateTime d = Convert.ToDateTime(when);
        TimeSpan span = DateTime.Now - d;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalMinutes < 60) return (int)span.TotalMinutes + " min ago";
        if (span.TotalHours < 24) return (int)span.TotalHours + " h ago";
        if (d.Date == DateTime.Today.AddDays(-1)) return "yesterday";
        return d.ToString("d MMM yyyy");
    }
}
