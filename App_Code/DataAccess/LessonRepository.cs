using System;
using System.Data;

/// <summary>
/// Lessons, vocabulary, saved words and lesson progress.
/// (Module: Learning Content)  SELECT, INSERT (complete / save word) and DELETE (unsave word).
/// </summary>
public static class LessonRepository
{
    private const string LessonSelect =
        "SELECT ls.LessonID, ls.CourseID, ls.Title, ls.Content, ls.VideoURL, ls.LessonOrder, ls.IsFreeSample, " +
        "c.Title AS CourseTitle, l.LanguageName, l.NativeName, l.LanguageCode, " +
        "(SELECT COUNT(*) FROM Lessons x WHERE x.CourseID = ls.CourseID AND x.IsPublished = 1) AS LessonCount, " +
        "(SELECT COUNT(*) FROM Lessons x WHERE x.CourseID = ls.CourseID AND x.IsPublished = 1 " +
        "   AND (x.LessonOrder < ls.LessonOrder OR (x.LessonOrder = ls.LessonOrder AND x.LessonID <= ls.LessonID))) AS Position " +
        "FROM Lessons ls INNER JOIN Courses c ON c.CourseID = ls.CourseID " +
        "INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
        "WHERE ls.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 ";

    /// <summary>SELECT: one published lesson with its course and language, or null.</summary>
    public static DataRow GetLesson(int lessonId)
    {
        DataTable t = Db.Query(LessonSelect + "AND ls.LessonID = @id", Db.P("@id", lessonId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>SELECT: a free sample lesson (the one asked for, or the first one if lessonId is 0).</summary>
    public static DataRow GetFreeSample(int lessonId)
    {
        DataTable t = lessonId > 0
            ? Db.Query(LessonSelect + "AND ls.IsFreeSample = 1 AND ls.LessonID = @id", Db.P("@id", lessonId))
            : Db.Query("SELECT TOP 1 * FROM (" + LessonSelect + "AND ls.IsFreeSample = 1) s ORDER BY s.LessonID");
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>SELECT: all free sample lessons (for the "try a lesson" list).</summary>
    public static DataTable GetFreeSamples()
    {
        return Db.Query(
            "SELECT ls.LessonID, ls.Title, c.Title AS CourseTitle, l.LanguageName, l.NativeName " +
            "FROM Lessons ls INNER JOIN Courses c ON c.CourseID = ls.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE ls.IsFreeSample = 1 AND ls.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 ORDER BY l.LanguageID");
    }

    /// <summary>SELECT: the words of a lesson, with an "IsSaved" flag for the member (use 0 for guests).</summary>
    public static DataTable GetVocabulary(int lessonId, int userId)
    {
        return Db.Query(
            "SELECT v.VocabID, v.Word, v.Translation, v.Pronunciation, v.AudioURL, v.ExampleSentence, v.ExampleTranslation, " +
            "CASE WHEN sw.SavedID IS NULL THEN 0 ELSE 1 END AS IsSaved " +
            "FROM VocabularyItems v LEFT JOIN SavedWords sw ON sw.VocabID = v.VocabID AND sw.UserID = @u " +
            "WHERE v.LessonID = @l ORDER BY v.VocabID",
            Db.P("@u", userId), Db.P("@l", lessonId));
    }

    /// <summary>The previous (direction -1) or next (direction +1) published lesson in the same course, or 0.</summary>
    public static int GetNeighbour(int courseId, int lessonId, int lessonOrder, int direction)
    {
        string sql = direction > 0
            ? "SELECT TOP 1 LessonID FROM Lessons WHERE CourseID = @c AND IsPublished = 1 AND (LessonOrder > @o OR (LessonOrder = @o AND LessonID > @id)) ORDER BY LessonOrder, LessonID"
            : "SELECT TOP 1 LessonID FROM Lessons WHERE CourseID = @c AND IsPublished = 1 AND (LessonOrder < @o OR (LessonOrder = @o AND LessonID < @id)) ORDER BY LessonOrder DESC, LessonID DESC";
        object r = Db.Scalar(sql, Db.P("@c", courseId), Db.P("@o", lessonOrder), Db.P("@id", lessonId));
        return r == null ? 0 : Convert.ToInt32(r);
    }

    public static bool IsCompleted(int userId, int lessonId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM LessonProgress WHERE UserID = @u AND LessonID = @l",
            Db.P("@u", userId), Db.P("@l", lessonId));
        return Convert.ToInt32(n) > 0;
    }

    /// <summary>INSERT: marks a lesson complete. Returns true only the first time (so XP is given once).</summary>
    public static bool MarkComplete(int userId, int lessonId)
    {
        int rows = Db.Execute(
            "IF NOT EXISTS (SELECT 1 FROM LessonProgress WHERE UserID = @u AND LessonID = @l) " +
            "INSERT INTO LessonProgress (UserID, LessonID, Status, CompletionDate) VALUES (@u, @l, 'Completed', @now)",
            Db.P("@u", userId), Db.P("@l", lessonId), Db.P("@now", DateTime.Now));
        return rows > 0;
    }

    public static bool IsWordSaved(int userId, int vocabId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM SavedWords WHERE UserID = @u AND VocabID = @v",
            Db.P("@u", userId), Db.P("@v", vocabId));
        return Convert.ToInt32(n) > 0;
    }

    /// <summary>INSERT: saves a word for flashcard review (only words from published lessons).</summary>
    public static void SaveWord(int userId, int vocabId)
    {
        Db.Execute(
            "IF NOT EXISTS (SELECT 1 FROM SavedWords WHERE UserID = @u AND VocabID = @v) " +
            "AND EXISTS (SELECT 1 FROM VocabularyItems v INNER JOIN Lessons l ON l.LessonID = v.LessonID WHERE v.VocabID = @v AND l.IsPublished = 1) " +
            "INSERT INTO SavedWords (UserID, VocabID, DateSaved, Box, NextReviewDate) VALUES (@u, @v, @now, 1, @today)",
            Db.P("@u", userId), Db.P("@v", vocabId), Db.P("@now", DateTime.Now), Db.P("@today", DateTime.Today));
    }

    /// <summary>DELETE: removes a saved word.</summary>
    public static void RemoveWord(int userId, int vocabId)
    {
        Db.Execute("DELETE FROM SavedWords WHERE UserID = @u AND VocabID = @v",
            Db.P("@u", userId), Db.P("@v", vocabId));
    }

    /// <summary>SELECT: how many words the member has saved for review.</summary>
    public static int GetSavedWordCount(int userId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM SavedWords WHERE UserID = @u", Db.P("@u", userId));
        return Convert.ToInt32(n);
    }
}
