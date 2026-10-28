-- LexiLearn stage 3: game results, leaderboard setting, badges, quizzes. Generated file; runs once.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE GameResults (
    ResultID  INT IDENTITY(1,1) PRIMARY KEY,
    UserID    INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    GameType  NVARCHAR(20) NOT NULL,          -- match | sentence | listening | speed | daily
    Score     INT NOT NULL,
    Total     INT NOT NULL,
    XPEarned  INT NOT NULL,
    PlayedAt  DATETIME2 NOT NULL DEFAULT GETDATE()
);
CREATE INDEX IX_GameResults_User ON GameResults (UserID, GameType, PlayedAt);

IF COL_LENGTH('Users', 'ShowOnLeaderboard') IS NULL
    ALTER TABLE Users ADD ShowOnLeaderboard BIT NOT NULL CONSTRAINT DF_Users_ShowOnLeaderboard DEFAULT 1;

INSERT INTO Badges (Name, Description, IconKey, Criteria) VALUES
  (N'First Steps', N'Finish your first lesson', N'mint', N'LESSONS:1'),
  (N'Bookworm', N'Finish 10 lessons', N'mint', N'LESSONS:10'),
  (N'Course Complete', N'Finish every lesson in a course', N'sun', N'COURSES:1'),
  (N'Word Collector', N'Save 20 words', N'coral', N'SAVED:20'),
  (N'Card Shark', N'Review 25 flashcards', N'coral', N'REVIEWED:25'),
  (N'On a Roll', N'Keep a 3-day streak', N'sun', N'STREAK:3'),
  (N'Week Warrior', N'Keep a 7-day streak', N'sun', N'STREAK:7'),
  (N'Unstoppable', N'Keep a 14-day streak', N'ink', N'STREAK:14'),
  (N'Rising Star', N'Earn 500 XP', N'mint', N'XP:500'),
  (N'Language Legend', N'Earn 2,000 XP', N'ink', N'XP:2000'),
  (N'Quiz Whiz', N'Pass a quiz', N'coral', N'QUIZ_PASS:1'),
  (N'Perfect Score', N'Get 100 percent on a quiz', N'sun', N'QUIZ_PERFECT:1'),
  (N'Game On', N'Play your first game', N'mint', N'GAMES:1'),
  (N'Game Master', N'Play 10 games', N'ink', N'GAMES:10'),
  (N'Polyglot', N'Study in 2 different languages', N'coral', N'LANGS:2');

DECLARE @course INT, @quiz INT;
SELECT @course = NULL; SELECT @course = CourseID FROM Courses WHERE Title = N'English for Beginners';
IF @course IS NOT NULL
BEGIN
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 1: Greetings and introductions', 5, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "Where are you from?" mean?', N'Words you use to say your name', N'The side opposite to left', N'A question about someone''s country', N'A polite word when you ask for something', N'C', NULL, N'"Where are you from?" means "A question about someone''s country" (wair ar yoo FROM).'),
    (@quiz, 'MCQ', N'What does "I am a student" mean?', N'Words to say that you study at a school or university', N'Polite words to get someone''s attention', N'The number 10', N'An animal from the sea or a river, also food', N'A', NULL, N'"I am a student" means "Words to say that you study at a school or university" (eye am a STYOO-dent).'),
    (@quiz, 'MCQ', N'What does "Goodbye" mean?', N'A word you say when you leave', N'Polite words when you meet someone for the first time', N'A hot drink made from leaves', N'Meat from a chicken', N'A', NULL, N'"Goodbye" means "A word you say when you leave" (good-BY).'),
    (@quiz, 'MCQ', N'What does "Hello" mean?', N'The side opposite to left', N'A friendly word to greet someone', N'The number 2', N'The number 5', N'B', NULL, N'"Hello" means "A friendly word to greet someone" (heh-LOH).'),
    (@quiz, 'MCQ', N'Which English word or phrase means "Words to say your country or city"?', N'Rice', N'Good evening', N'Family', N'I am from...', N'D', NULL, N'"I am from..." means "Words to say your country or city" (eye am FROM).'),
    (@quiz, 'MCQ', N'Which English word or phrase means "A question to ask someone''s name"?', N'Coffee', N'What is your name?', N'Family', N'I am from...', N'B', NULL, N'"What is your name?" means "A question to ask someone''s name" (wot iz yor NAYM).'),
    (@quiz, 'Fill', N'Type the English word or phrase for this meaning: A greeting you use after about six o''clock', NULL, NULL, NULL, NULL, NULL, N'Good evening', N'"Good evening" means "A greeting you use after about six o''clock" (good EEV-ning).'),
    (@quiz, 'Fill', N'Type the English word or phrase for this meaning: Words to show that you are grateful', NULL, NULL, NULL, NULL, NULL, N'Thank you', N'"Thank you" means "Words to show that you are grateful" (THANK yoo).');
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 2: Numbers, food and directions', 6, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "Straight" mean?', N'Going forward with no turns', N'Small white grains cooked as food', N'The number 3', N'Words to show that you are grateful', N'A', NULL, N'"Straight" means "Going forward with no turns" (strayt).'),
    (@quiz, 'MCQ', N'What does "Bus" mean?', N'A greeting you use after about six o''clock', N'A large vehicle that carries many people', N'The number 2', N'A friendly word to greet someone', N'B', NULL, N'"Bus" means "A large vehicle that carries many people" (bus).'),
    (@quiz, 'MCQ', N'What does "Excuse me" mean?', N'A question about how someone feels', N'Polite words to get someone''s attention', N'A greeting from noon until the evening', N'Words to say that you study at a school or university', N'B', NULL, N'"Excuse me" means "Polite words to get someone''s attention" (ik-SKYOOZ mee).'),
    (@quiz, 'MCQ', N'What does "Nine" mean?', N'The number 4', N'Baked food made from flour', N'The number 10', N'The number 9', N'D', NULL, N'"Nine" means "The number 9" (nyn).'),
    (@quiz, 'MCQ', N'Which English word or phrase means "The number 5"?', N'Hello', N'Good afternoon', N'One', N'Five', N'D', NULL, N'"Five" means "The number 5" (fyv).'),
    (@quiz, 'MCQ', N'Which English word or phrase means "The side opposite to left"?', N'Five', N'Hello', N'Six', N'Right', N'D', NULL, N'"Right" means "The side opposite to left" (ryt).'),
    (@quiz, 'Fill', N'Type the English word or phrase for this meaning: A hot brown drink', NULL, NULL, NULL, NULL, NULL, N'Coffee', N'"Coffee" means "A hot brown drink" (KOF-ee).'),
    (@quiz, 'Fill', N'Type the English word or phrase for this meaning: The number 2', NULL, NULL, NULL, NULL, NULL, N'Two', N'"Two" means "The number 2" (too).');
END

SELECT @course = NULL; SELECT @course = CourseID FROM Courses WHERE Title = N'Malay for Beginners';
IF @course IS NOT NULL
BEGIN
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 1: Greetings and introductions', 5, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "Selamat malam" mean?', N'Five', N'Excuse me or sorry', N'Tea', N'Good night or good evening', N'D', NULL, N'"Selamat malam" means "Good night or good evening" (suh-LAH-mat MAH-lam).'),
    (@quiz, 'MCQ', N'What does "Apa khabar?" mean?', N'Nine', N'Bus', N'How are you?', N'Two', N'C', NULL, N'"Apa khabar?" means "How are you?" (AH-pah KHAH-bar).'),
    (@quiz, 'MCQ', N'What does "Selamat pagi" mean?', N'Good morning', N'Good night or good evening', N'Coffee', N'Excuse me or sorry', N'A', NULL, N'"Selamat pagi" means "Good morning" (suh-LAH-mat PAH-gee).'),
    (@quiz, 'MCQ', N'What does "Anda" mean?', N'You (polite)', N'I come from...', N'Good afternoon or good evening', N'Water', N'A', NULL, N'"Anda" means "You (polite)" (AHN-dah).'),
    (@quiz, 'MCQ', N'Which Malay word or phrase means "My name is..."?', N'Maaf', N'Air', N'Teh', N'Nama saya...', N'D', NULL, N'"Nama saya..." means "My name is..." (NAH-mah SAH-yah).'),
    (@quiz, 'MCQ', N'Which Malay word or phrase means "You are welcome"?', N'Sama-sama', N'Roti', N'Empat', N'Kopi', N'A', NULL, N'"Sama-sama" means "You are welcome" (SAH-mah SAH-mah).'),
    (@quiz, 'Fill', N'Type this in Malay: I am fine', NULL, NULL, NULL, NULL, NULL, N'Khabar baik', N'"Khabar baik" means "I am fine" (KHAH-bar BA-eek).'),
    (@quiz, 'Fill', N'Type this in Malay: Nice to meet you', NULL, NULL, NULL, NULL, NULL, N'Senang berjumpa dengan anda', N'"Senang berjumpa dengan anda" means "Nice to meet you" (suh-NAHNG ber-JOOM-pah DUH-ngan AHN-dah).');
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 2: Numbers, food and directions', 6, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "Empat" mean?', N'Please help or help', N'Four', N'Tea', N'Nice to meet you', N'B', NULL, N'"Empat" means "Four" (UHM-pat).'),
    (@quiz, 'MCQ', N'What does "Maaf" mean?', N'Seven', N'Ten', N'Excuse me or sorry', N'You (polite)', N'C', NULL, N'"Maaf" means "Excuse me or sorry" (MAH-af).'),
    (@quiz, 'MCQ', N'What does "Kereta api" mean?', N'Good night or good evening', N'How are you?', N'Train', N'Coffee', N'C', NULL, N'"Kereta api" means "Train" (kuh-RAY-tah AH-pee).'),
    (@quiz, 'MCQ', N'What does "Enam" mean?', N'Six', N'Seven', N'You are welcome', N'Left', N'A', NULL, N'"Enam" means "Six" (UH-nam).'),
    (@quiz, 'MCQ', N'Which Malay word or phrase means "Fish"?', N'Enam', N'Satu', N'Senang berjumpa dengan anda', N'Ikan', N'D', NULL, N'"Ikan" means "Fish" (EE-kan).'),
    (@quiz, 'MCQ', N'Which Malay word or phrase means "Bus"?', N'Enam', N'Kanan', N'Bas', N'Tolong', N'C', NULL, N'"Bas" means "Bus" (bas).'),
    (@quiz, 'Fill', N'Type this in Malay: Nine', NULL, NULL, NULL, NULL, NULL, N'Sembilan', N'"Sembilan" means "Nine" (sum-BEE-lan).'),
    (@quiz, 'Fill', N'Type this in Malay: Straight on', NULL, NULL, NULL, NULL, NULL, N'Terus', N'"Terus" means "Straight on" (TUH-roos).');
END

SELECT @course = NULL; SELECT @course = CourseID FROM Courses WHERE Title = N'Mandarin for Beginners';
IF @course IS NOT NULL
BEGIN
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 1: Greetings and introductions', 5, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "你叫什么名字？" mean?', N'What is your name?', N'Family members', N'Excuse me or sorry', N'Six', N'A', NULL, N'"你叫什么名字？" means "What is your name?" (nǐ jiào shén me míng zi).'),
    (@quiz, 'MCQ', N'What does "再见" mean?', N'Goodbye', N'Family members', N'Where', N'Train', N'A', NULL, N'"再见" means "Goodbye" (zài jiàn).'),
    (@quiz, 'MCQ', N'What does "不客气" mean?', N'What is your name?', N'Five', N'Goodbye', N'You are welcome', N'D', NULL, N'"不客气" means "You are welcome" (bú kè qi).'),
    (@quiz, 'MCQ', N'What does "早上好" mean?', N'Nice to meet you', N'Good morning', N'Coffee', N'Nine', N'B', NULL, N'"早上好" means "Good morning" (zǎo shang hǎo).'),
    (@quiz, 'MCQ', N'Which Mandarin word or phrase means "Thank you"?', N'谢谢', N'直走', N'米饭', N'鸡肉', N'A', NULL, N'"谢谢" means "Thank you" (xiè xie).'),
    (@quiz, 'MCQ', N'Which Mandarin word or phrase means "I am..."?', N'家人', N'五', N'我是...', N'茶', N'C', NULL, N'"我是..." means "I am..." (wǒ shì).'),
    (@quiz, 'Fill', N'Type the pinyin for 我 (I or me)', NULL, NULL, NULL, NULL, NULL, N'wǒ', N'"我" means "I or me" (wǒ).'),
    (@quiz, 'Fill', N'Type the pinyin for 晚上好 (Good evening)', NULL, NULL, NULL, NULL, NULL, N'wǎn shang hǎo', N'"晚上好" means "Good evening" (wǎn shang hǎo).');
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 2: Numbers, food and directions', 6, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "火车" mean?', N'Train', N'I or me', N'Help', N'Four', N'A', NULL, N'"火车" means "Train" (huǒ chē).'),
    (@quiz, 'MCQ', N'What does "二" mean?', N'You are welcome', N'I or me', N'Two', N'Three', N'C', NULL, N'"二" means "Two" (èr).'),
    (@quiz, 'MCQ', N'What does "鸡肉" mean?', N'Excuse me or sorry', N'Bus', N'Chicken', N'Student', N'C', NULL, N'"鸡肉" means "Chicken" (jī ròu).'),
    (@quiz, 'MCQ', N'What does "对不起" mean?', N'Five', N'Good afternoon', N'Excuse me or sorry', N'Train', N'C', NULL, N'"对不起" means "Excuse me or sorry" (duì bu qǐ).'),
    (@quiz, 'MCQ', N'Which Mandarin word or phrase means "Tea"?', N'很高兴认识你', N'四', N'茶', N'你好吗？', N'C', NULL, N'"茶" means "Tea" (chá).'),
    (@quiz, 'MCQ', N'Which Mandarin word or phrase means "Help"?', N'帮助', N'我', N'下午好', N'五', N'A', NULL, N'"帮助" means "Help" (bāng zhù).'),
    (@quiz, 'Fill', N'Type the pinyin for 六 (Six)', NULL, NULL, NULL, NULL, NULL, N'liù', N'"六" means "Six" (liù).'),
    (@quiz, 'Fill', N'Type the pinyin for 鱼 (Fish)', NULL, NULL, NULL, NULL, NULL, N'yú', N'"鱼" means "Fish" (yú).');
END

SELECT @course = NULL; SELECT @course = CourseID FROM Courses WHERE Title = N'Japanese for Beginners';
IF @course IS NOT NULL
BEGIN
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 1: Greetings and introductions', 5, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "こんにちは" mean?', N'I come from...', N'You are welcome', N'Hello or good afternoon', N'Coffee', N'C', NULL, N'"こんにちは" means "Hello or good afternoon" (konnichiwa).'),
    (@quiz, 'MCQ', N'What does "学生" mean?', N'Bus', N'One', N'Student', N'Family', N'C', NULL, N'"学生" means "Student" (gakusei).'),
    (@quiz, 'MCQ', N'What does "おはようございます" mean?', N'Water', N'How are you?', N'Good morning', N'Good evening', N'C', NULL, N'"おはようございます" means "Good morning" (ohayou gozaimasu).'),
    (@quiz, 'MCQ', N'What does "どういたしまして" mean?', N'Student', N'I or me', N'You are welcome', N'Excuse me or sorry', N'C', NULL, N'"どういたしまして" means "You are welcome" (douitashimashite).'),
    (@quiz, 'MCQ', N'Which Japanese word or phrase means "My name is..."?', N'電車', N'わたしの名前は...です', N'九', N'家族', N'B', NULL, N'"わたしの名前は...です" means "My name is..." (watashi no namae wa ... desu).'),
    (@quiz, 'MCQ', N'Which Japanese word or phrase means "I come from..."?', N'まっすぐ', N'パン', N'...から来ました', N'水', N'C', NULL, N'"...から来ました" means "I come from..." (kara kimashita).'),
    (@quiz, 'Fill', N'Type the romaji for さようなら (Goodbye)', NULL, NULL, NULL, NULL, NULL, N'sayounara', N'"さようなら" means "Goodbye" (sayounara).'),
    (@quiz, 'Fill', N'Type the romaji for こんばんは (Good evening)', NULL, NULL, NULL, NULL, NULL, N'konbanwa', N'"こんばんは" means "Good evening" (konbanwa).');
  INSERT INTO Quizzes (CourseID, Title, TimeLimit, PassMark, IsPublished) VALUES (@course, N'Quiz 2: Numbers, food and directions', 6, 60, 1);
  SET @quiz = SCOPE_IDENTITY();
  INSERT INTO Questions (QuizID, QuestionType, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, CorrectText, Explanation) VALUES
    (@quiz, 'MCQ', N'What does "五" mean?', N'Student', N'Five', N'Help', N'Fish', N'B', NULL, N'"五" means "Five" (go).'),
    (@quiz, 'MCQ', N'What does "一" mean?', N'Where', N'Eight', N'One', N'I or me', N'C', NULL, N'"一" means "One" (ichi).'),
    (@quiz, 'MCQ', N'What does "二" mean?', N'Good evening', N'Bus', N'Fish', N'Two', N'D', NULL, N'"二" means "Two" (ni).'),
    (@quiz, 'MCQ', N'What does "電車" mean?', N'Six', N'Left', N'Train', N'Two', N'C', NULL, N'"電車" means "Train" (densha).'),
    (@quiz, 'MCQ', N'Which Japanese word or phrase means "Bus"?', N'どういたしまして', N'バス', N'魚', N'十', N'B', NULL, N'"バス" means "Bus" (basu).'),
    (@quiz, 'MCQ', N'Which Japanese word or phrase means "Coffee"?', N'六', N'どこ', N'お元気ですか', N'コーヒー', N'D', NULL, N'"コーヒー" means "Coffee" (koohii).'),
    (@quiz, 'Fill', N'Type the romaji for 右 (Right)', NULL, NULL, NULL, NULL, NULL, N'migi', N'"右" means "Right" (migi).'),
    (@quiz, 'Fill', N'Type the romaji for 六 (Six)', NULL, NULL, NULL, NULL, NULL, N'roku', N'"六" means "Six" (roku).');
END

COMMIT TRANSACTION;
