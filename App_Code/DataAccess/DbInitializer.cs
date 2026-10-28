using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web.Hosting;

/// <summary>
/// Runs once when the website starts. On the very first run it:
///   1. creates the LexiLearn database in SQL Server LocalDB,
///   2. runs Database/01_schema.sql (tables) and Database/02_seed.sql (starter data),
///   3. creates the Owner admin account from the settings in Web.config.
/// After that it does nothing, so it is safe to start the site many times.
/// </summary>
public static class DbInitializer
{
    public static void EnsureCreated()
    {
        try
        {
            CreateDatabaseIfMissing();
            if (!TableExists("Users"))
            {
                RunScript("01_schema.sql");
                RunScript("02_seed.sql");
            }
            EnsureStarterContent();
            EnsureStage3();
            EnsureOwner();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "LexiLearn could not set up its database. Make sure SQL Server LocalDB is installed " +
                "(it is included with Visual Studio) and that the connection strings in Web.config are correct. " +
                "Details: " + ex.Message, ex);
        }
    }

    private static void CreateDatabaseIfMissing()
    {
        string master = ConfigurationManager.ConnectionStrings["MasterDb"].ConnectionString;
        Db.Execute(master, "IF DB_ID(N'LexiLearn') IS NULL CREATE DATABASE [LexiLearn];", 60);
    }

    private static bool TableExists(string tableName)
    {
        object count = Db.Scalar("SELECT COUNT(*) FROM sys.tables WHERE name = @n", Db.P("@n", tableName));
        return Convert.ToInt32(count) > 0;
    }

    private static void RunScript(string fileName)
    {
        string path = HostingEnvironment.MapPath("~/Database/" + fileName);
        string sql = File.ReadAllText(path, Encoding.UTF8);
        Db.Execute(Db.ConnectionString, sql, 120);
    }

    /// <summary>Loads the starter courses and lessons the first time (when there are no courses yet).</summary>
    private static void EnsureStarterContent()
    {
        object count = Db.Scalar("SELECT COUNT(*) FROM Courses");
        if (Convert.ToInt32(count) == 0) RunScript("03_content.sql");
    }

    /// <summary>Adds the stage 3 tables, badges and quizzes the first time (when GameResults does not exist yet).</summary>
    private static void EnsureStage3()
    {
        if (!TableExists("GameResults")) RunScript("04_stage3.sql");
    }

    /// <summary>Creates the Owner account (you) the first time, using the OwnerName/OwnerEmail/OwnerPassword settings.</summary>
    private static void EnsureOwner()
    {
        object count = Db.Scalar("SELECT COUNT(*) FROM Users WHERE AdminLevel = 'Owner'");
        if (Convert.ToInt32(count) > 0) return;

        string name = ConfigurationManager.AppSettings["OwnerName"] ?? "Site Owner";
        string email = UserRepository.NormalizeEmail(ConfigurationManager.AppSettings["OwnerEmail"]);
        string password = ConfigurationManager.AppSettings["OwnerPassword"] ?? "Owner@12345";
        string hash = PasswordHasher.Hash(password);

        Db.Execute(
            "IF EXISTS (SELECT 1 FROM Users WHERE Email = @e) " +
            "  UPDATE Users SET Role = 'Admin', AdminLevel = 'Owner', Status = 'Active', IsEmailVerified = 1 WHERE Email = @e " +
            "ELSE " +
            "  INSERT INTO Users (FullName, Email, PasswordHash, Role, AdminLevel, Status, IsEmailVerified, MustChangePassword, DateRegistered) " +
            "  VALUES (@n, @e, @h, 'Admin', 'Owner', 'Active', 1, 0, @now); " +
            "IF NOT EXISTS (SELECT 1 FROM UserStats s INNER JOIN Users u ON u.UserID = s.UserID WHERE u.Email = @e) " +
            "  INSERT INTO UserStats (UserID) SELECT UserID FROM Users WHERE Email = @e;",
            Db.P("@n", name), Db.P("@e", email), Db.P("@h", hash), Db.P("@now", DateTime.Now));
    }
}
