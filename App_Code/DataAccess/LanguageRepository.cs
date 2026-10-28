using System.Data;

/// <summary>SELECT queries for the Languages table.</summary>
public static class LanguageRepository
{
    public static DataTable GetActive()
    {
        return Db.Query("SELECT LanguageID, LanguageName, NativeName, LanguageCode, Description FROM Languages WHERE IsActive = 1 ORDER BY LanguageID");
    }

    /// <summary>SELECT: every active language with how many courses and words it has.</summary>
    public static DataTable GetWithCounts()
    {
        return Db.Query(
            "SELECT l.LanguageID, l.LanguageName, l.NativeName, l.LanguageCode, l.Description, " +
            "(SELECT COUNT(*) FROM Courses c WHERE c.LanguageID = l.LanguageID AND c.IsPublished = 1) AS CourseCount, " +
            "(SELECT COUNT(*) FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID " +
            "   INNER JOIN Courses c ON c.CourseID = ls.CourseID " +
            "   WHERE c.LanguageID = l.LanguageID AND c.IsPublished = 1 AND ls.IsPublished = 1) AS WordCount " +
            "FROM Languages l WHERE l.IsActive = 1 ORDER BY l.LanguageID");
    }
}
