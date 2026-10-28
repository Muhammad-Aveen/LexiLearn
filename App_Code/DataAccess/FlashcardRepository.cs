using System;
using System.Data;

/// <summary>
/// Flashcards with spaced repetition (the Leitner box method).
/// A saved word sits in box 1 to 5. Right answers move it up and make the gap before the next review longer;
/// "Again" puts it back to box 1. Gaps in days: box 1 = 1, box 2 = 2, box 3 = 4, box 4 = 8, box 5 = 16.
/// </summary>
public static class FlashcardRepository
{
    private const string Joins =
        "FROM SavedWords sw INNER JOIN VocabularyItems v ON v.VocabID = sw.VocabID " +
        "INNER JOIN Lessons ls ON ls.LessonID = v.LessonID INNER JOIN Courses c ON c.CourseID = ls.CourseID " +
        "INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
        "WHERE sw.UserID = @u AND ls.IsPublished = 1 AND c.IsPublished = 1 ";

    private const string Columns =
        "v.VocabID, v.Word, v.Translation, v.Pronunciation, v.ExampleSentence, v.ExampleTranslation, l.LanguageCode, sw.Box ";

    /// <summary>SELECT: cards that are due today (or earlier), hardest first.</summary>
    public static DataTable GetDue(int userId, int max)
    {
        return Db.Query("SELECT TOP (@n) " + Columns + Joins + "AND sw.NextReviewDate <= @today ORDER BY sw.Box, sw.NextReviewDate, v.VocabID",
            Db.P("@u", userId), Db.P("@n", max), Db.P("@today", DateTime.Today));
    }

    /// <summary>SELECT: random saved cards, used for "practise anyway".</summary>
    public static DataTable GetRandom(int userId, int max)
    {
        return Db.Query("SELECT TOP (@n) " + Columns + Joins + "ORDER BY NEWID()",
            Db.P("@u", userId), Db.P("@n", max));
    }

    public static int CountSaved(int userId)
    {
        object n = Db.Scalar("SELECT COUNT(*) " + Joins, Db.P("@u", userId));
        return Convert.ToInt32(n);
    }

    public static int CountDue(int userId)
    {
        object n = Db.Scalar("SELECT COUNT(*) " + Joins + "AND sw.NextReviewDate <= @today",
            Db.P("@u", userId), Db.P("@today", DateTime.Today));
        return Convert.ToInt32(n);
    }

    /// <summary>The date the next card becomes due, or null.</summary>
    public static DateTime? GetNextReviewDate(int userId)
    {
        object d = Db.Scalar("SELECT MIN(sw.NextReviewDate) " + Joins, Db.P("@u", userId));
        return d == null ? (DateTime?)null : Convert.ToDateTime(d);
    }

    /// <summary>
    /// UPDATE: moves a card to its new box and sets the next review date.
    /// rating: "again" (back to box 1), "good" (one box up) or "easy" (two boxes up).
    /// Returns false if the word is not one of this member's saved words.
    /// </summary>
    public static bool ApplyReview(int userId, int vocabId, string rating)
    {
        if (rating != "again" && rating != "good" && rating != "easy") return false;
        int rows = Db.Execute(
            "UPDATE sw SET Box = n.NewBox, " +
            "NextReviewDate = DATEADD(DAY, CASE n.NewBox WHEN 1 THEN 1 WHEN 2 THEN 2 WHEN 3 THEN 4 WHEN 4 THEN 8 ELSE 16 END, @today), " +
            "LastReviewed = @now " +
            "FROM SavedWords sw CROSS APPLY (SELECT CASE @r WHEN 'again' THEN 1 " +
            "   WHEN 'good' THEN CASE WHEN sw.Box < 5 THEN sw.Box + 1 ELSE 5 END " +
            "   ELSE CASE WHEN sw.Box < 4 THEN sw.Box + 2 ELSE 5 END END AS NewBox) n " +
            "WHERE sw.UserID = @u AND sw.VocabID = @v",
            Db.P("@r", rating), Db.P("@u", userId), Db.P("@v", vocabId),
            Db.P("@today", DateTime.Today), Db.P("@now", DateTime.Now));
        return rows > 0;
    }

    /// <summary>INSERT: saves every word from the member's enrolled courses. Returns how many were added.</summary>
    public static int AddAllFromMyCourses(int userId)
    {
        return Db.Execute(
            "INSERT INTO SavedWords (UserID, VocabID, DateSaved, Box, NextReviewDate) " +
            "SELECT @u, v.VocabID, @now, 1, @today FROM VocabularyItems v " +
            "INNER JOIN Lessons ls ON ls.LessonID = v.LessonID INNER JOIN Courses c ON c.CourseID = ls.CourseID " +
            "INNER JOIN Enrollments e ON e.CourseID = c.CourseID AND e.UserID = @u " +
            "WHERE ls.IsPublished = 1 AND c.IsPublished = 1 " +
            "AND NOT EXISTS (SELECT 1 FROM SavedWords sw WHERE sw.UserID = @u AND sw.VocabID = v.VocabID)",
            Db.P("@u", userId), Db.P("@now", DateTime.Now), Db.P("@today", DateTime.Today));
    }
}
