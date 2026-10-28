using System;
using System.Data;
using System.Text;

/// <summary>
/// All database work for courses and enrolments.
/// (Module: Course Catalogue and Enrolment)  SELECT, INSERT (enrol) and DELETE (unenrol).
/// </summary>
public static class CourseRepository
{
    /// <summary>SELECT: published courses with optional filters (language, level, search words).</summary>
    public static DataTable Search(int languageId, string level, string text)
    {
        StringBuilder sql = new StringBuilder(
            "SELECT c.CourseID, c.Title, c.Description, c.Level, l.LanguageID, l.LanguageName, l.NativeName, " +
            "(SELECT COUNT(*) FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS LessonCount, " +
            "(SELECT COUNT(*) FROM Enrollments e WHERE e.CourseID = c.CourseID) AS LearnerCount " +
            "FROM Courses c INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE c.IsPublished = 1 AND l.IsActive = 1 ");

        System.Collections.Generic.List<System.Data.SqlClient.SqlParameter> p =
            new System.Collections.Generic.List<System.Data.SqlClient.SqlParameter>();

        if (languageId > 0) { sql.Append("AND c.LanguageID = @lang "); p.Add(Db.P("@lang", languageId)); }
        if (!string.IsNullOrEmpty(level)) { sql.Append("AND c.Level = @level "); p.Add(Db.P("@level", level)); }
        if (!string.IsNullOrWhiteSpace(text))
        {
            sql.Append("AND (c.Title LIKE @like OR c.Description LIKE @like OR l.LanguageName LIKE @like OR l.NativeName LIKE @like) ");
            string safe = text.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            p.Add(Db.P("@like", "%" + safe + "%"));
        }
        sql.Append("ORDER BY l.LanguageID, c.Level, c.Title");
        return Db.Query(sql.ToString(), p.ToArray());
    }

    /// <summary>SELECT: one published course with its language, or null.</summary>
    public static DataRow GetCourse(int courseId)
    {
        DataTable t = Db.Query(
            "SELECT c.CourseID, c.Title, c.Description, c.Level, l.LanguageID, l.LanguageName, l.NativeName, l.LanguageCode, " +
            "(SELECT COUNT(*) FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS LessonCount, " +
            "(SELECT COUNT(*) FROM VocabularyItems v INNER JOIN Lessons ls ON ls.LessonID = v.LessonID WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS WordCount, " +
            "(SELECT COUNT(*) FROM Enrollments e WHERE e.CourseID = c.CourseID) AS LearnerCount " +
            "FROM Courses c INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE c.CourseID = @id AND c.IsPublished = 1 AND l.IsActive = 1",
            Db.P("@id", courseId));
        return t.Rows.Count == 0 ? null : t.Rows[0];
    }

    /// <summary>SELECT: the published lessons of a course, with a "Done" flag for the given member (0 = guest).</summary>
    public static DataTable GetLessons(int courseId, int userId)
    {
        return Db.Query(
            "SELECT ls.LessonID, ls.Title, ls.LessonOrder, ls.IsFreeSample, " +
            "(SELECT COUNT(*) FROM VocabularyItems v WHERE v.LessonID = ls.LessonID) AS WordCount, " +
            "CASE WHEN lp.ProgressID IS NULL THEN 0 ELSE 1 END AS IsDone " +
            "FROM Lessons ls LEFT JOIN LessonProgress lp ON lp.LessonID = ls.LessonID AND lp.UserID = @u " +
            "WHERE ls.CourseID = @c AND ls.IsPublished = 1 ORDER BY ls.LessonOrder, ls.LessonID",
            Db.P("@u", userId), Db.P("@c", courseId));
    }

    public static bool IsEnrolled(int userId, int courseId)
    {
        object n = Db.Scalar("SELECT COUNT(*) FROM Enrollments WHERE UserID = @u AND CourseID = @c",
            Db.P("@u", userId), Db.P("@c", courseId));
        return Convert.ToInt32(n) > 0;
    }

    /// <summary>INSERT: enrols a member in a published course (does nothing if already enrolled).</summary>
    public static void Enroll(int userId, int courseId)
    {
        Db.Execute(
            "IF NOT EXISTS (SELECT 1 FROM Enrollments WHERE UserID = @u AND CourseID = @c) " +
            "AND EXISTS (SELECT 1 FROM Courses WHERE CourseID = @c AND IsPublished = 1) " +
            "INSERT INTO Enrollments (UserID, CourseID, EnrollDate) VALUES (@u, @c, @now)",
            Db.P("@u", userId), Db.P("@c", courseId), Db.P("@now", DateTime.Now));
    }

    /// <summary>DELETE: removes the enrolment. Lesson progress is kept, so re-enrolling continues where they stopped.</summary>
    public static void Unenroll(int userId, int courseId)
    {
        Db.Execute("DELETE FROM Enrollments WHERE UserID = @u AND CourseID = @c",
            Db.P("@u", userId), Db.P("@c", courseId));
    }

    /// <summary>SELECT: the member's enrolled courses with progress and the next lesson to do.</summary>
    public static DataTable GetMyCourses(int userId)
    {
        return Db.Query(
            "SELECT c.CourseID, c.Title, c.Level, l.LanguageName, l.NativeName, " +
            "(SELECT COUNT(*) FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS TotalLessons, " +
            "(SELECT COUNT(*) FROM LessonProgress lp INNER JOIN Lessons ls ON ls.LessonID = lp.LessonID " +
            "   WHERE lp.UserID = @u AND ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS DoneLessons, " +
            "(SELECT TOP 1 ls.LessonID FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1 " +
            "   AND ls.LessonID NOT IN (SELECT LessonID FROM LessonProgress WHERE UserID = @u) " +
            "   ORDER BY ls.LessonOrder, ls.LessonID) AS NextLessonID, " +
            "(SELECT TOP 1 ls.LessonID FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1 " +
            "   ORDER BY ls.LessonOrder, ls.LessonID) AS FirstLessonID " +
            "FROM Enrollments e INNER JOIN Courses c ON c.CourseID = e.CourseID " +
            "INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE e.UserID = @u AND c.IsPublished = 1 ORDER BY e.EnrollDate DESC",
            Db.P("@u", userId));
    }

    /// <summary>SELECT: up to 3 published courses the member has not joined, preferring their chosen language.</summary>
    public static DataTable GetRecommended(int userId, int preferredLanguageId)
    {
        return Db.Query(
            "SELECT TOP 3 c.CourseID, c.Title, c.Level, l.LanguageName, l.NativeName, " +
            "(SELECT COUNT(*) FROM Lessons ls WHERE ls.CourseID = c.CourseID AND ls.IsPublished = 1) AS LessonCount " +
            "FROM Courses c INNER JOIN Languages l ON l.LanguageID = c.LanguageID " +
            "WHERE c.IsPublished = 1 AND l.IsActive = 1 " +
            "AND c.CourseID NOT IN (SELECT CourseID FROM Enrollments WHERE UserID = @u) " +
            "ORDER BY CASE WHEN c.LanguageID = @pref THEN 0 ELSE 1 END, c.CourseID",
            Db.P("@u", userId), Db.P("@pref", preferredLanguageId));
    }
}
