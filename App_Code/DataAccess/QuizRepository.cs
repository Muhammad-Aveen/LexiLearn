using System;
using System.Data;

/// <summary>Quizzes, questions and attempts. (Module: Quizzes)  SELECT, and INSERT for each attempt.</summary>
public static class QuizRepository
{
    /// <summary>SELECT: published quizzes of the courses the member joined, with their best score and attempts.</summary>
    public static DataTable GetForUser(int userId)
    {
        return Db.Query(
            "SELECT q.QuizID, q.Title, q.TimeLimit, q.PassMark, c.CourseID, c.Title AS CourseTitle, l.NativeName, " +
            "(SELECT COUNT(*) FROM Questions x WHERE x.QuizID = q.QuizID) AS QuestionCount, " +
            "(SELECT COUNT(*) FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.UserID = @u) AS Attempts, " +
            "(SELECT MAX(a.Score * 100 / a.TotalQuestions) FROM QuizAttempts a WHERE a.QuizID = q.QuizID AND a.UserID = @u AND a.TotalQuestions > 0) AS BestPercent " +
            "FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "INNER JOIN Enrollments e ON e.CourseID = c.CourseID AND e.UserID = @u " +
            "WHERE q.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1 ORDER BY l.LanguageID, q.QuizID",
            Db.P("@u", userId));
    }

    public static DataRow GetQuiz(int quizId)
    {
        DataTable t = Db.Query(
            "SELECT q.QuizID, q.CourseID, q.Title, q.TimeLimit, q.PassMark, c.Title AS CourseTitle, l.NativeName, l.LanguageCode " +
            "FROM Quizzes q INNER JOIN Courses c ON c.CourseID = q.CourseID INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE q.QuizID = @id AND q.IsPublished = 1 AND c.IsPublished = 1 AND l.IsActive = 1",
            Db.P("@id", quizId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>SELECT: all questions of a quiz, including the right answers (these never go to the browser).</summary>
    public static DataTable GetQuestions(int quizId)
    {
        return Db.Query(
            "SELECT QuestionID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation " +
            "FROM Questions WHERE QuizID = @id ORDER BY QuestionID",
            Db.P("@id", quizId));
    }

    /// <summary>INSERT: saves one attempt.</summary>
    public static void SaveAttempt(int userId, int quizId, int score, int total)
    {
        Db.Execute("INSERT INTO QuizAttempts (UserID, QuizID, Score, TotalQuestions, AttemptDate) VALUES (@u, @q, @s, @t, @now)",
            Db.P("@u", userId), Db.P("@q", quizId), Db.P("@s", score), Db.P("@t", total), Db.P("@now", DateTime.Now));
    }

    public static int CountAttemptsToday(int userId, int quizId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM QuizAttempts WHERE UserID = @u AND QuizID = @q AND AttemptDate >= @today",
            Db.P("@u", userId), Db.P("@q", quizId), Db.P("@today", DateTime.Today));
        return Convert.ToInt32(n);
    }

    /// <summary>SELECT: the member's latest attempts (their history).</summary>
    public static DataTable GetRecentAttempts(int userId, int max)
    {
        return Db.Query(
            "SELECT TOP (@n) a.AttemptID, q.Title AS QuizTitle, c.Title AS CourseTitle, a.Score, a.TotalQuestions, a.AttemptDate, " +
            "CASE WHEN a.TotalQuestions > 0 AND a.Score * 100 >= q.PassMark * a.TotalQuestions THEN 1 ELSE 0 END AS Passed " +
            "FROM QuizAttempts a INNER JOIN Quizzes q ON q.QuizID = a.QuizID INNER JOIN Courses c ON c.CourseID = q.CourseID " +
            "WHERE a.UserID = @u ORDER BY a.AttemptDate DESC, a.AttemptID DESC",
            Db.P("@u", userId), Db.P("@n", max));
    }
}
