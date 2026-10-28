using System;
using System.Globalization;
using System.Text;

/// <summary>Marks typed quiz answers. Ignores capital letters, spaces, punctuation and accent marks on Latin letters.</summary>
public static class QuizGrader
{
    /// <summary>"Xi\u00e8 xie!" and "xiexie" both become "xiexie".</summary>
    public static string Normalize(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        string decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        StringBuilder sb = new StringBuilder();
        foreach (char ch in decomposed)
        {
            UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat == UnicodeCategory.NonSpacingMark)
            {
                // drop accents on a, e, i... but keep marks that belong to other scripts (for example Japanese)
                if (sb.Length > 0 && sb[sb.Length - 1] < 128) continue;
                sb.Append(ch);
                continue;
            }
            if (char.IsLetterOrDigit(ch)) sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>The stored answer may list alternatives separated by a vertical bar.</summary>
    public static bool IsTextCorrect(string typed, string acceptedAnswers)
    {
        string given = Normalize(typed);
        if (given.Length == 0 || string.IsNullOrEmpty(acceptedAnswers)) return false;
        foreach (string option in acceptedAnswers.Split('|'))
        {
            if (given == Normalize(option)) return true;
        }
        return false;
    }
}
