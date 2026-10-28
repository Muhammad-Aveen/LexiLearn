-- =====================================================================
-- LexiLearn database schema  (SQL Server / LocalDB)  - 23 tables
-- Runs automatically on first start. You can also run it manually in SSMS
-- against an empty database named LexiLearn.
-- =====================================================================

CREATE TABLE Languages (
    LanguageID    INT IDENTITY(1,1) PRIMARY KEY,
    LanguageName  NVARCHAR(60)  NOT NULL UNIQUE,
    NativeName    NVARCHAR(80)  NOT NULL,
    LanguageCode  NVARCHAR(10)  NOT NULL,          -- speech code: en-US, ms-MY, zh-CN, ja-JP
    Description   NVARCHAR(500) NULL,
    FlagImage     NVARCHAR(250) NULL,
    IsActive      BIT NOT NULL DEFAULT 1
);

CREATE TABLE Users (
    UserID             INT IDENTITY(1,1) PRIMARY KEY,
    FullName           NVARCHAR(100) NOT NULL,
    Email              NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash       NVARCHAR(200) NOT NULL,
    Role               NVARCHAR(20)  NOT NULL DEFAULT 'Member',   -- Member | Admin
    AdminLevel         NVARCHAR(20)  NULL,                         -- Owner | SuperAdmin | Admin (admins only)
    Status             NVARCHAR(20)  NOT NULL DEFAULT 'Pending',   -- Pending | Active | Suspended
    IsEmailVerified    BIT NOT NULL DEFAULT 0,
    MustChangePassword BIT NOT NULL DEFAULT 0,
    FailedLoginCount   INT NOT NULL DEFAULT 0,
    LockoutUntil       DATETIME2 NULL,
    PreferredLanguageID INT NULL REFERENCES Languages(LanguageID),
    CurrentLevel       NVARCHAR(5) NOT NULL DEFAULT 'A1',
    DailyGoal          INT NOT NULL DEFAULT 5,
    ReminderEnabled    BIT NOT NULL DEFAULT 0,
    ReminderTime       TIME NULL,
    LastReminderSent   DATE NULL,
    LastLogin          DATETIME2 NULL,
    DateRegistered     DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Courses (
    CourseID         INT IDENTITY(1,1) PRIMARY KEY,
    LanguageID       INT NOT NULL REFERENCES Languages(LanguageID) ON DELETE CASCADE,
    Title            NVARCHAR(150) NOT NULL,
    Description      NVARCHAR(1000) NULL,
    Level            NVARCHAR(5) NOT NULL DEFAULT 'A1',
    ThumbnailURL     NVARCHAR(250) NULL,
    IsPublished      BIT NOT NULL DEFAULT 0,
    CreatedDate      DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedBy   INT NULL,
    LastModifiedDate DATETIME2 NULL
);

CREATE TABLE Lessons (
    LessonID         INT IDENTITY(1,1) PRIMARY KEY,
    CourseID         INT NOT NULL REFERENCES Courses(CourseID) ON DELETE CASCADE,
    Title            NVARCHAR(150) NOT NULL,
    Content          NVARCHAR(MAX) NULL,
    VideoURL         NVARCHAR(300) NULL,
    LessonOrder      INT NOT NULL DEFAULT 1,
    IsFreeSample     BIT NOT NULL DEFAULT 0,
    IsPublished      BIT NOT NULL DEFAULT 0,
    LastModifiedBy   INT NULL,
    LastModifiedDate DATETIME2 NULL
);

CREATE TABLE VocabularyItems (
    VocabID            INT IDENTITY(1,1) PRIMARY KEY,
    LessonID           INT NOT NULL REFERENCES Lessons(LessonID) ON DELETE CASCADE,
    Word               NVARCHAR(150) NOT NULL,
    Translation        NVARCHAR(150) NOT NULL,
    Pronunciation      NVARCHAR(150) NULL,      -- romanisation: pinyin / romaji / phonetic
    AudioURL           NVARCHAR(300) NULL,      -- optional real audio file; otherwise browser speech is used
    ExampleSentence    NVARCHAR(400) NULL,
    ExampleTranslation NVARCHAR(400) NULL
);

CREATE TABLE Enrollments (
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
    UserID       INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    CourseID     INT NOT NULL REFERENCES Courses(CourseID) ON DELETE CASCADE,
    EnrollDate   DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Enroll UNIQUE (UserID, CourseID)
);

CREATE TABLE SavedWords (
    SavedID        INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    VocabID        INT NOT NULL REFERENCES VocabularyItems(VocabID) ON DELETE CASCADE,
    DateSaved      DATETIME2 NOT NULL DEFAULT GETDATE(),
    Box            INT NOT NULL DEFAULT 1,                 -- spaced repetition box 1..5
    NextReviewDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    LastReviewed   DATETIME2 NULL,
    CONSTRAINT UQ_Saved UNIQUE (UserID, VocabID)
);

CREATE TABLE Quizzes (
    QuizID      INT IDENTITY(1,1) PRIMARY KEY,
    CourseID    INT NOT NULL REFERENCES Courses(CourseID) ON DELETE CASCADE,
    Title       NVARCHAR(150) NOT NULL,
    TimeLimit   INT NOT NULL DEFAULT 0,        -- minutes, 0 = untimed
    PassMark    INT NOT NULL DEFAULT 60,       -- percent
    IsPublished BIT NOT NULL DEFAULT 0
);

CREATE TABLE Questions (
    QuestionID   INT IDENTITY(1,1) PRIMARY KEY,
    QuizID       INT NOT NULL REFERENCES Quizzes(QuizID) ON DELETE CASCADE,
    QuestionType NVARCHAR(10) NOT NULL DEFAULT 'MCQ',      -- MCQ | Fill
    QuestionText NVARCHAR(500) NOT NULL,
    OptionA      NVARCHAR(200) NULL,
    OptionB      NVARCHAR(200) NULL,
    OptionC      NVARCHAR(200) NULL,
    OptionD      NVARCHAR(200) NULL,
    CorrectAnswer NCHAR(1) NULL,                           -- A-D for MCQ
    CorrectText  NVARCHAR(200) NULL,                       -- answer for Fill questions
    Explanation  NVARCHAR(500) NULL
);

CREATE TABLE QuizAttempts (
    AttemptID      INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    QuizID         INT NOT NULL REFERENCES Quizzes(QuizID) ON DELETE CASCADE,
    Score          INT NOT NULL,
    TotalQuestions INT NOT NULL,
    AttemptDate    DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE LessonProgress (
    ProgressID     INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    LessonID       INT NOT NULL REFERENCES Lessons(LessonID) ON DELETE CASCADE,
    Status         NVARCHAR(20) NOT NULL DEFAULT 'Completed',
    CompletionDate DATETIME2 NULL,
    CONSTRAINT UQ_Progress UNIQUE (UserID, LessonID)
);

CREATE TABLE ForumPosts (
    PostID   INT IDENTITY(1,1) PRIMARY KEY,
    UserID   INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    CourseID INT NOT NULL REFERENCES Courses(CourseID) ON DELETE CASCADE,
    Title    NVARCHAR(200) NOT NULL,
    Body     NVARCHAR(MAX) NOT NULL,
    PostDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsHidden BIT NOT NULL DEFAULT 0
);

-- UserID has no cascade here (SQL Server forbids two cascade paths); the app removes a user's replies first.
CREATE TABLE ForumReplies (
    ReplyID   INT IDENTITY(1,1) PRIMARY KEY,
    PostID    INT NOT NULL REFERENCES ForumPosts(PostID) ON DELETE CASCADE,
    UserID    INT NOT NULL REFERENCES Users(UserID),
    ReplyText NVARCHAR(MAX) NOT NULL,
    ReplyDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsHidden  BIT NOT NULL DEFAULT 0
);

CREATE TABLE EmailOtps (
    OtpID     INT IDENTITY(1,1) PRIMARY KEY,
    Email     NVARCHAR(150) NOT NULL,
    Purpose   NVARCHAR(20)  NOT NULL,                      -- Register | Reset
    CodeHash  NVARCHAR(100) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    Attempts  INT NOT NULL DEFAULT 0,
    IsUsed    BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
CREATE INDEX IX_EmailOtps_Lookup ON EmailOtps (Email, Purpose, CreatedAt);

CREATE TABLE UserStats (
    UserID           INT PRIMARY KEY REFERENCES Users(UserID) ON DELETE CASCADE,
    TotalXP          INT NOT NULL DEFAULT 0,
    Level            INT NOT NULL DEFAULT 1,
    CurrentStreak    INT NOT NULL DEFAULT 0,
    LongestStreak    INT NOT NULL DEFAULT 0,
    LastActivityDate DATE NULL
);

CREATE TABLE DailyActivity (
    ActivityID          INT IDENTITY(1,1) PRIMARY KEY,
    UserID              INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    ActivityDate        DATE NOT NULL,
    XPEarned            INT NOT NULL DEFAULT 0,
    ActivitiesCompleted INT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_Daily UNIQUE (UserID, ActivityDate)
);

CREATE TABLE Badges (
    BadgeID     INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(80)  NOT NULL UNIQUE,
    Description NVARCHAR(250) NOT NULL,
    IconKey     NVARCHAR(40)  NULL,
    Criteria    NVARCHAR(80)  NOT NULL                     -- e.g. STREAK:7, XP:1000, QUIZ_PASS:1
);

CREATE TABLE UserBadges (
    UserBadgeID INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    BadgeID     INT NOT NULL REFERENCES Badges(BadgeID) ON DELETE CASCADE,
    DateEarned  DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_UserBadge UNIQUE (UserID, BadgeID)
);

CREATE TABLE Notifications (
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    Title          NVARCHAR(120) NOT NULL,
    Message        NVARCHAR(500) NOT NULL,
    LinkURL        NVARCHAR(250) NULL,
    IsRead         BIT NOT NULL DEFAULT 0,
    CreatedAt      DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE ForumReports (
    ReportID   INT IDENTITY(1,1) PRIMARY KEY,
    TargetType NVARCHAR(10) NOT NULL,                      -- Post | Reply
    TargetID   INT NOT NULL,
    ReportedBy INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    Reason     NVARCHAR(300) NOT NULL,
    Status     NVARCHAR(20) NOT NULL DEFAULT 'Open',       -- Open | Resolved | Dismissed
    CreatedAt  DATETIME2 NOT NULL DEFAULT GETDATE(),
    ReviewedBy INT NULL
);

CREATE TABLE ContactMessages (
    MessageID INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL,
    Subject   NVARCHAR(150) NOT NULL,
    Message   NVARCHAR(2000) NOT NULL,
    IsRead    BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);

-- No foreign key on purpose: the log must survive even if an admin account is removed.
CREATE TABLE AdminActivityLog (
    LogID       INT IDENTITY(1,1) PRIMARY KEY,
    AdminUserID INT NULL,
    AdminName   NVARCHAR(100) NOT NULL,
    Action      NVARCHAR(60)  NOT NULL,
    EntityType  NVARCHAR(40)  NULL,
    EntityID    INT NULL,
    Details     NVARCHAR(500) NULL,
    CreatedAt   DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE AdminInvitations (
    InvitationID INT IDENTITY(1,1) PRIMARY KEY,
    Email        NVARCHAR(150) NOT NULL,
    TokenHash    NVARCHAR(100) NOT NULL,
    InvitedBy    INT NULL,
    ExpiresAt    DATETIME2 NOT NULL,
    Status       NVARCHAR(20) NOT NULL DEFAULT 'Pending',  -- Pending | Accepted | Revoked | Expired
    CreatedAt    DATETIME2 NOT NULL DEFAULT GETDATE(),
    AcceptedAt   DATETIME2 NULL
);
