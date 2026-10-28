using System;
using System.Data;
using System.Text;

/// <summary>Rules for how much XP each game gives. The server works this out, never the browser.</summary>
public static class GameRules
{
    public static bool IsValidGame(string game)
    {
        return game == "match" || game == "sentence" || game == "listening" || game == "speed" || game == "daily";
    }

    public static string Title(string game)
    {
        switch (game)
        {
            case "match": return "Match Pairs";
            case "sentence": return "Sentence Builder";
            case "listening": return "Listening Challenge";
            case "speed": return "Speed Round";
            default: return "Daily Challenge";
        }
    }

    /// <summary>Fixed number of questions for the games that have one (0 = the browser decides).</summary>
    public static int FixedTotal(string game)
    {
        switch (game)
        {
            case "match": return 100;       // score is an accuracy percentage
            case "sentence": return 5;
            case "listening": return 8;
            case "daily": return 5;
            default: return 0;
        }
    }

    /// <summary>XP for one play. Scores are clamped so a tampered request cannot give a huge number.</summary>
    public static int Xp(string game, int score, int total)
    {
        if (score < 0) score = 0;
        switch (game)
        {
            case "match":
                if (score > 100) score = 100;
                return 10 + score * 15 / 100;                 // 10 to 25
            case "sentence":
                if (score > 5) score = 5;
                return score * 5;                             // 0 to 25
            case "listening":
                if (score > 8) score = 8;
                return score * 3;                             // 0 to 24
            case "speed":
                if (score > 60) score = 60;
                return Math.Min(30, score * 2);               // 0 to 30
            case "daily":
                if (score > 5) score = 5;
                return score * 4 + (score == 5 ? 20 : 0);     // 0 to 40
        }
        return 0;
    }
}

/// <summary>Words for the games, and the saved results (INSERT / SELECT on GameResults).</summary>
public static class GameRepository
{
    /// <summary>
    /// Which enrolled course to practise with: the one asked for, else one in the member's main language, else the newest.
    /// Returns 0 if the member has not enrolled in anything.
    /// </summary>
    public static int PickCourse(int userId, int requestedCourseId)
    {
        object r = Db.Scalar(
            "SELECT TOP 1 e.CourseID FROM Enrollments e INNER JOIN Courses c ON c.CourseID = e.CourseID " +
            "INNER JOIN Users u ON u.UserID = e.UserID " +
            "WHERE e.UserID = @u AND c.IsPublished = 1 " +
            "ORDER BY CASE WHEN c.CourseID = @req THEN 0 WHEN c.LanguageID = u.PreferredLanguageID THEN 1 ELSE 2 END, e.EnrollDate DESC",
            Db.P("@u", userId), Db.P("@req", requestedCourseId));
        return r == null ? 0 : Convert.ToInt32(r);
    }

    /// <summary>SELECT: words of one course. seed = 0 gives a random order; any other seed gives a fixed order (daily challenge).</summary>
    public static DataTable GetWords(int courseId, int count, bool needSentences, int seed)
    {
        StringBuilder sql = new StringBuilder(
            "SELECT TOP (@n) v.VocabID, v.Word, v.Translation, v.Pronunciation, v.ExampleSentence, v.ExampleTranslation, l.LanguageCode " +
            "FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID " +
            "INNER JOIN Courses c ON c.CourseID = ls.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE c.CourseID = @c AND ls.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 ");
        if (needSentences) sql.Append("AND v.ExampleSentence IS NOT NULL AND v.ExampleTranslation IS NOT NULL ");
        sql.Append(seed == 0 ? "ORDER BY NEWID()" : "ORDER BY CHECKSUM(v.VocabID, @seed)");
        return Db.Query(sql.ToString(), Db.P("@c", courseId), Db.P("@n", count), Db.P("@seed", seed));
    }

    /// <summary>INSERT: saves one finished game.</summary>
    public static void Save(int userId, string game, int score, int total, int xp)
    {
        Db.Execute("INSERT INTO GameResults (UserID, GameType, Score, Total, XPEarned, PlayedAt) VALUES (@u, @g, @s, @t, @x, @now)",
            Db.P("@u", userId), Db.P("@g", game), Db.P("@s", score), Db.P("@t", total), Db.P("@x", xp), Db.P("@now", DateTime.Now));
    }

    public static int CountToday(int userId, string game)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM GameResults WHERE UserID = @u AND GameType = @g AND PlayedAt >= @today",
            Db.P("@u", userId), Db.P("@g", game), Db.P("@today", DateTime.Today));
        return Convert.ToInt32(n);
    }

    public static int CountAll(int userId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM GameResults WHERE UserID = @u", Db.P("@u", userId));
        return Convert.ToInt32(n);
    }

    /// <summary>Best score for a game, or -1 if never played.</summary>
    public static int GetBest(int userId, string game)
    {
        object n = Db.Scalar("SELECT MAX(Score) FROM GameResults WHERE UserID = @u AND GameType = @g",
            Db.P("@u", userId), Db.P("@g", game));
        return n == null ? -1 : Convert.ToInt32(n);
    }

    /// <summary>SELECT: the same word for everyone on a given day, from the member's main language (or any language).</summary>
    public static DataRow GetWordOfTheDay(int languageId)
    {
        object count = Db.Scalar(
            "SELECT COUNT(*) FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID " +
            "INNER JOIN Courses c ON c.CourseID = ls.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE ls.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 AND (@lang = 0 OR c.LanguageID = @lang)",
            Db.P("@lang", languageId));
        int total = Convert.ToInt32(count);
        if (total == 0) return null;

        int index = (DateTime.Today.DayOfYear * 7 + DateTime.Today.Year) % total;
        DataTable t = Db.Query(
            "SELECT v.VocabID, v.Word, v.Translation, v.Pronunciation, l.LanguageCode, l.NativeName " +
            "FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID " +
            "INNER JOIN Courses c ON c.CourseID = ls.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE ls.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 AND (@lang = 0 OR c.LanguageID = @lang) " +
            "ORDER BY v.VocabID OFFSET @i ROWS FETCH NEXT 1 ROWS ONLY",
            Db.P("@lang", languageId), Db.P("@i", index));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }
}
