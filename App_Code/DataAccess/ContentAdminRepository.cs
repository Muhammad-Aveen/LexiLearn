using System;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// All admin database work for learning content: languages, courses, lessons, vocabulary, quizzes, questions and badges.
/// Every method is plain INSERT / SELECT / UPDATE / DELETE with parameters.
/// Save methods return null on success or a message to show the admin.
/// </summary>
public static class ContentAdminRepository
{
    public const string Conflict = "CONFLICT";

    private static string Friendly(SqlException ex, string duplicateMessage, string inUseMessage)
    {
        if (ex.Number == 2627 || ex.Number == 2601) return duplicateMessage;
        if (ex.Number == 547) return inUseMessage;
        throw ex;
    }

    private static int NewId(object scopeIdentity) { return Convert.ToInt32(scopeIdentity); }

    // ================= Languages =================
    public static DataTable GetLanguages()
    {
        return Db.Query(
            "SELECT l.LanguageID, l.LanguageName, l.NativeName, l.LanguageCode, l.Description, l.IsActive, " +
            "(SELECT COUNT(*) FROM Courses c WHERE c.LanguageID = l.LanguageID) AS CourseCount FROM Languages l ORDER BY l.LanguageID");
    }

    public static DataRow GetLanguage(int id)
    {
        DataTable t = Db.Query("SELECT LanguageID, LanguageName, NativeName, LanguageCode, Description, IsActive FROM Languages WHERE LanguageID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static string SaveLanguage(int id, string name, string nativeName, string code, string description, bool active, out int savedId)
    {
        savedId = id;
        try
        {
            if (id == 0)
                savedId = NewId(Db.Scalar("INSERT INTO Languages (LanguageName, NativeName, LanguageCode, Description, IsActive) VALUES (@n, @nn, @c, @d, @a); SELECT SCOPE_IDENTITY();",
                    Db.P("@n", name), Db.P("@nn", nativeName), Db.P("@c", code), Db.P("@d", description), Db.P("@a", active)));
            else
                Db.Execute("UPDATE Languages SET LanguageName = @n, NativeName = @nn, LanguageCode = @c, Description = @d, IsActive = @a WHERE LanguageID = @id",
                    Db.P("@n", name), Db.P("@nn", nativeName), Db.P("@c", code), Db.P("@d", description), Db.P("@a", active), Db.P("@id", id));
            return null;
        }
        catch (SqlException ex) { return Friendly(ex, "A language with that name already exists.", "This language is in use."); }
    }

    public static string DeleteLanguage(int id)
    {
        if (Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Courses WHERE LanguageID = @id", Db.P("@id", id))) > 0)
            return "This language still has courses. Delete them first, or switch the language to inactive instead.";
        try
        {
            Db.Execute("DELETE FROM Languages WHERE LanguageID = @id", Db.P("@id", id));
            return null;
        }
        catch (SqlException ex) { return Friendly(ex, "", "Some members chose this language as their main language. Switch it to inactive instead."); }
    }

    // ================= Courses =================
    public static DataTable GetCourseOptions()
    {
        return Db.Query("SELECT c.CourseID, c.Title, l.LanguageName FROM Courses c INNER JOIN Languages l ON l.LanguageID = c.LanguageID ORDER BY l.LanguageID, c.Title");
    }

    public static DataTable GetCourses(int languageId)
    {
        return Db.Query(
            "SELECT c.CourseID, c.Title, c.Level, c.IsPublished, c.LastModifiedDate, m.FullName AS EditedBy, l.LanguageName, l.NativeName, " +
            "(SELECT COUNT(*) FROM Lessons x WHERE x.CourseID = c.CourseID) AS LessonCount, " +
            "(SELECT COUNT(*) FROM Enrollments e WHERE e.CourseID = c.CourseID) AS Enrolled " +
            "FROM Courses c INNER JOIN Languages l ON l.LanguageID = c.LanguageID LEFT JOIN Users m ON m.UserID = c.LastModifiedBy " +
            "WHERE (@lang = 0 OR c.LanguageID = @lang) ORDER BY l.LanguageID, c.Title",
            Db.P("@lang", languageId));
    }

    public static DataRow GetCourse(int id)
    {
        DataTable t = Db.Query("SELECT CourseID, LanguageID, Title, Description, Level, IsPublished, LastModifiedDate FROM Courses WHERE CourseID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>loadedTicks is the "last changed" stamp the admin saw when opening the form; if it changed, someone else saved first.</summary>
    public static string SaveCourse(int id, int languageId, string title, string description, string level, bool published, int adminId, long loadedTicks, out int savedId)
    {
        savedId = id;
        try
        {
            if (id == 0)
            {
                savedId = NewId(Db.Scalar(
                    "INSERT INTO Courses (LanguageID, Title, Description, Level, IsPublished, CreatedDate, LastModifiedBy, LastModifiedDate) VALUES (@l, @t, @d, @lv, @p, @now, @a, @now); SELECT SCOPE_IDENTITY();",
                    Db.P("@l", languageId), Db.P("@t", title), Db.P("@d", description), Db.P("@lv", level), Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now)));
                return null;
            }
            object cur = Db.Scalar("SELECT LastModifiedDate FROM Courses WHERE CourseID = @id", Db.P("@id", id));
            if ((cur == null ? 0 : Convert.ToDateTime(cur).Ticks) != loadedTicks) return Conflict;
            Db.Execute("UPDATE Courses SET LanguageID = @l, Title = @t, Description = @d, Level = @lv, IsPublished = @p, LastModifiedBy = @a, LastModifiedDate = @now WHERE CourseID = @id",
                Db.P("@l", languageId), Db.P("@t", title), Db.P("@d", description), Db.P("@lv", level), Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now), Db.P("@id", id));
            return null;
        }
        catch (SqlException ex) { return Friendly(ex, "That course already exists.", "This course is in use."); }
    }

    public static void SetCoursePublished(int id, bool published, int adminId)
    {
        Db.Execute("UPDATE Courses SET IsPublished = @p, LastModifiedBy = @a, LastModifiedDate = @now WHERE CourseID = @id",
            Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now), Db.P("@id", id));
    }

    /// <summary>DELETE: removes the course AND (by cascade) its lessons, words, quizzes, enrolments, progress and forum posts.</summary>
    public static void DeleteCourse(int id)
    {
        Db.Execute("DELETE FROM Courses WHERE CourseID = @id", Db.P("@id", id));
    }

    // ================= Lessons =================
    public static DataTable GetLessons(int courseId)
    {
        return Db.Query(
            "SELECT ls.LessonID, ls.CourseID, ls.Title, ls.LessonOrder, ls.IsFreeSample, ls.IsPublished, ls.LastModifiedDate, m.FullName AS EditedBy, c.Title AS CourseTitle, " +
            "(SELECT COUNT(*) FROM VocabularyItems v WHERE v.LessonID = ls.LessonID) AS WordCount " +
            "FROM Lessons ls INNER JOIN Courses c ON c.CourseID = ls.CourseID LEFT JOIN Users m ON m.UserID = ls.LastModifiedBy " +
            "WHERE (@c = 0 OR ls.CourseID = @c) ORDER BY c.CourseID, ls.LessonOrder, ls.LessonID",
            Db.P("@c", courseId));
    }

    public static DataRow GetLesson(int id)
    {
        DataTable t = Db.Query("SELECT LessonID, CourseID, Title, Content, VideoURL, LessonOrder, IsFreeSample, IsPublished, LastModifiedDate FROM Lessons WHERE LessonID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static string SaveLesson(int id, int courseId, string title, string content, string videoUrl, int order, bool free, bool published, int adminId, long loadedTicks, out int savedId)
    {
        savedId = id;
        try
        {
            if (id == 0)
            {
                savedId = NewId(Db.Scalar(
                    "INSERT INTO Lessons (CourseID, Title, Content, VideoURL, LessonOrder, IsFreeSample, IsPublished, LastModifiedBy, LastModifiedDate) VALUES (@c, @t, @co, @v, @o, @f, @p, @a, @now); SELECT SCOPE_IDENTITY();",
                    Db.P("@c", courseId), Db.P("@t", title), Db.P("@co", content), Db.P("@v", videoUrl), Db.P("@o", order), Db.P("@f", free), Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now)));
                return null;
            }
            object cur = Db.Scalar("SELECT LastModifiedDate FROM Lessons WHERE LessonID = @id", Db.P("@id", id));
            if ((cur == null ? 0 : Convert.ToDateTime(cur).Ticks) != loadedTicks) return Conflict;
            Db.Execute("UPDATE Lessons SET CourseID = @c, Title = @t, Content = @co, VideoURL = @v, LessonOrder = @o, IsFreeSample = @f, IsPublished = @p, LastModifiedBy = @a, LastModifiedDate = @now WHERE LessonID = @id",
                Db.P("@c", courseId), Db.P("@t", title), Db.P("@co", content), Db.P("@v", videoUrl), Db.P("@o", order), Db.P("@f", free), Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now), Db.P("@id", id));
            return null;
        }
        catch (SqlException ex) { return Friendly(ex, "That lesson already exists.", "This lesson is in use."); }
    }

    public static void SetLessonPublished(int id, bool published, int adminId)
    {
        Db.Execute("UPDATE Lessons SET IsPublished = @p, LastModifiedBy = @a, LastModifiedDate = @now WHERE LessonID = @id",
            Db.P("@p", published), Db.P("@a", adminId), Db.P("@now", DateTime.Now), Db.P("@id", id));
    }

    public static void DeleteLesson(int id)
    {
        Db.Execute("DELETE FROM Lessons WHERE LessonID = @id", Db.P("@id", id));
    }

    // ================= Vocabulary =================
    public static DataTable GetLessonOptions()
    {
        return Db.Query(
            "SELECT ls.LessonID, ls.CourseID, c.Title + N': ' + CAST(ls.LessonOrder AS NVARCHAR(10)) + N'. ' + ls.Title AS Label " +
            "FROM Lessons ls INNER JOIN Courses c ON c.CourseID = ls.CourseID ORDER BY c.CourseID, ls.LessonOrder, ls.LessonID");
    }

    public static DataTable GetVocabulary(int courseId, int lessonId)
    {
        return Db.Query(
            "SELECT TOP 300 v.VocabID, v.Word, v.Translation, v.Pronunciation, v.ExampleSentence, ls.Title AS LessonTitle, ls.LessonOrder, c.Title AS CourseTitle " +
            "FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID INNER JOIN Courses c ON c.CourseID = ls.CourseID " +
            "WHERE (@c = 0 OR c.CourseID = @c) AND (@l = 0 OR v.LessonID = @l) ORDER BY c.CourseID, ls.LessonOrder, v.VocabID",
            Db.P("@c", courseId), Db.P("@l", lessonId));
    }

    public static DataRow GetVocab(int id)
    {
        DataTable t = Db.Query("SELECT v.VocabID, v.LessonID, ls.CourseID, v.Word, v.Translation, v.Pronunciation, v.AudioURL, v.ExampleSentence, v.ExampleTranslation FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID WHERE v.VocabID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static void SaveVocab(int id, int lessonId, string word, string translation, string pron, string audio, string example, string exampleTranslation, out int savedId)
    {
        savedId = id;
        if (id == 0)
            savedId = NewId(Db.Scalar(
                "INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, AudioURL, ExampleSentence, ExampleTranslation) VALUES (@l, @w, @t, @p, @a, @e, @et); SELECT SCOPE_IDENTITY();",
                Db.P("@l", lessonId), Db.P("@w", word), Db.P("@t", translation), Db.P("@p", pron), Db.P("@a", audio), Db.P("@e", example), Db.P("@et", exampleTranslation)));
        else
            Db.Execute("UPDATE VocabularyItems SET LessonID = @l, Word = @w, Translation = @t, Pronunciation = @p, AudioURL = @a, ExampleSentence = @e, ExampleTranslation = @et WHERE VocabID = @id",
                Db.P("@l", lessonId), Db.P("@w", word), Db.P("@t", translation), Db.P("@p", pron), Db.P("@a", audio), Db.P("@e", example), Db.P("@et", exampleTranslation), Db.P("@id", id));
    }

    public static void DeleteVocab(int id)
    {
        Db.Execute("DELETE FROM VocabularyItems WHERE VocabID = @id", Db.P("@id", id));
    }

    // ================= Quizzes and questions =================
    public static DataTable GetQuizzes()
    {
        return Db.Query(
            "SELECT q.QuizID, q.CourseID, q.Title, q.TimeLimit, q.PassMark, q.IsPublished, c.Title AS CourseTitle, " +
            "(SELECT COUNT(*) FROM Questions x WHERE x.QuizID = q.QuizID) AS QuestionCount, " +
            "(SELECT COUNT(*) FROM QuizAttempts a WHERE a.QuizID = q.QuizID) AS Attempts " +
            "FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID ORDER BY c.CourseID, q.QuizID");
    }

    public static DataRow GetQuizRow(int id)
    {
        DataTable t = Db.Query("SELECT q.QuizID, q.CourseID, q.Title, q.TimeLimit, q.PassMark, q.IsPublished, c.Title AS CourseTitle FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID WHERE q.QuizID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static void SaveQuiz(int id, int courseId, string title, int timeLimit, int passMark, bool published, out int savedId)
    {
        savedId = id;
        if (id == 0)
            savedId = NewId(Db.Scalar("INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@c, @t, @tl, @pm, @p); SELECT SCOPE_IDENTITY();",
                Db.P("@c", courseId), Db.P("@t", title), Db.P("@tl", timeLimit), Db.P("@pm", passMark), Db.P("@p", published)));
        else
            Db.Execute("UPDATE Quizzes SET CourseID = @c, Title = @t, TimeLimit = @tl, PassMark = @pm, IsPublished = @p WHERE QuizID = @id",
                Db.P("@c", courseId), Db.P("@t", title), Db.P("@tl", timeLimit), Db.P("@pm", passMark), Db.P("@p", published), Db.P("@id", id));
    }

    public static void SetQuizPublished(int id, bool published)
    {
        Db.Execute("UPDATE Quizzes SET IsPublished = @p WHERE QuizID = @id", Db.P("@p", published), Db.P("@id", id));
    }

    public static void DeleteQuiz(int id)
    {
        Db.Execute("DELETE FROM Quizzes WHERE QuizID = @id", Db.P("@id", id));
    }

    public static DataRow GetQuestion(int id)
    {
        DataTable t = Db.Query("SELECT QuestionID, QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation FROM Questions WHERE QuestionID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static void SaveQuestion(int id, int quizId, string type, string text, string a, string b, string c, string d, string correctLetter, string correctText, string explanation, out int savedId)
    {
        savedId = id;
        if (id == 0)
            savedId = NewId(Db.Scalar(
                "INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES (@q, @ty, @tx, @a, @b, @c, @d, @cl, @ct, @ex); SELECT SCOPE_IDENTITY();",
                Db.P("@q", quizId), Db.P("@ty", type), Db.P("@tx", text), Db.P("@a", a), Db.P("@b", b), Db.P("@c", c), Db.P("@d", d), Db.P("@cl", correctLetter), Db.P("@ct", correctText), Db.P("@ex", explanation)));
        else
            Db.Execute("UPDATE Questions SET QuestionType = @ty, QuestionText = @tx, OptionA = @a, OptionB = @b, OptionC = @c, OptionD = @d, CorrectAnswer = @cl, CorrectText = @ct, Explanation = @ex WHERE QuestionID = @id",
                Db.P("@ty", type), Db.P("@tx", text), Db.P("@a", a), Db.P("@b", b), Db.P("@c", c), Db.P("@d", d), Db.P("@cl", correctLetter), Db.P("@ct", correctText), Db.P("@ex", explanation), Db.P("@id", id));
    }

    public static void DeleteQuestion(int id)
    {
        Db.Execute("DELETE FROM Questions WHERE QuestionID = @id", Db.P("@id", id));
    }

    // ================= Badges =================
    public static DataTable GetBadges()
    {
        return Db.Query("SELECT b.BadgeID, b.Name, b.Description, b.IconKey, b.Criteria, (SELECT COUNT(*) FROM UserBadges u WHERE u.BadgeID = b.BadgeID) AS EarnedCount FROM Badges b ORDER BY b.BadgeID");
    }

    public static DataRow GetBadge(int id)
    {
        DataTable t = Db.Query("SELECT BadgeID, Name, Description, IconKey, Criteria FROM Badges WHERE BadgeID = @id", Db.P("@id", id));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    public static string SaveBadge(int id, string name, string description, string icon, string criteria, out int savedId)
    {
        savedId = id;
        try
        {
            if (id == 0)
                savedId = NewId(Db.Scalar("INSERT INTO Badges (Name, Description, IconKey, Criteria) VALUES (@n, @d, @i, @c); SELECT SCOPE_IDENTITY();",
                    Db.P("@n", name), Db.P("@d", description), Db.P("@i", icon), Db.P("@c", criteria)));
            else
                Db.Execute("UPDATE Badges SET Name = @n, Description = @d, IconKey = @i, Criteria = @c WHERE BadgeID = @id",
                    Db.P("@n", name), Db.P("@d", description), Db.P("@i", icon), Db.P("@c", criteria), Db.P("@id", id));
            return null;
        }
        catch (SqlException ex) { return Friendly(ex, "A badge with that name already exists.", "This badge is in use."); }
    }

    public static void DeleteBadge(int id)
    {
        Db.Execute("DELETE FROM Badges WHERE BadgeID = @id", Db.P("@id", id));
    }
}
