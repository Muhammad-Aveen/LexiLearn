using System.Web.Script.Serialization;

/// <summary>Builds a safe JSON data block that the page's JavaScript reads (flashcards, games).</summary>
public static class JsonHelper
{
    /// <summary>Returns a script tag holding the data. Characters that could close the tag early are escaped.</summary>
    public static string ScriptTag(string id, object data)
    {
        JavaScriptSerializer serializer = new JavaScriptSerializer();
        serializer.MaxJsonLength = int.MaxValue;
        string json = serializer.Serialize(data);
        json = json.Replace("<", "\\u003c").Replace(">", "\\u003e").Replace("&", "\\u0026")
                   .Replace("\u2028", "\\u2028").Replace("\u2029", "\\u2029");
        return "<script type=\"application/json\" id=\"" + id + "\">" + json + "</script>";
    }
}
