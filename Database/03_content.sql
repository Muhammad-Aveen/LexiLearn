-- LexiLearn starter content: 4 courses, 20 lessons, vocabulary with pronunciation and examples.
-- Runs automatically once, when the Courses table is empty. Generated file.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @lang INT, @course INT, @lesson INT;

SELECT @lang = LanguageID FROM Languages WHERE LanguageCode = N'en-US';
INSERT INTO Courses (LanguageID, Title, Description, Level, IsPublished) VALUES (@lang, N'English for Beginners', N'Everyday English for study, work and travel: greetings, introductions, numbers, food and finding your way. Meanings are explained in simple English.', N'A1', 1);
SET @course = SCOPE_IDENTITY();
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Greetings', N'<p>Start every conversation with a friendly greeting. The right greeting depends on the time of day, but <strong>hello</strong> works at any time.</p><p>After a greeting, people often ask <em>How are you?</em> A common answer is <em>I am fine, thank you. And you?</em></p><div class="tip"><strong>Tip:</strong> Say the greeting with a smile and look at the person. It makes you sound warm and confident.</div>', 1, 1, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Hello', N'A friendly word to greet someone', N'heh-LOH', N'Hello! Nice to meet you.', NULL),
  (@lesson, N'Good morning', N'A greeting you use before noon', N'good MOR-ning', N'Good morning, teacher.', NULL),
  (@lesson, N'Good afternoon', N'A greeting from noon until the evening', N'good af-ter-NOON', N'Good afternoon, everyone.', NULL),
  (@lesson, N'Good evening', N'A greeting you use after about six o''clock', N'good EEV-ning', N'Good evening, Mr Lee.', NULL),
  (@lesson, N'Goodbye', N'A word you say when you leave', N'good-BY', N'Goodbye! See you tomorrow.', NULL),
  (@lesson, N'How are you?', N'A question about how someone feels', N'how ar YOO', N'Hi Tom, how are you?', NULL),
  (@lesson, N'Thank you', N'Words to show that you are grateful', N'THANK yoo', N'Thank you for your help.', NULL),
  (@lesson, N'Please', N'A polite word when you ask for something', N'pleez', N'Can I have some water, please?', NULL);
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Introducing Yourself', N'<p>Use <strong>My name is</strong> or <strong>I am</strong> to introduce yourself. Then ask the other person''s name and where they are from.</p><div class="tip"><strong>Tip:</strong> <em>Nice to meet you</em> is the polite thing to say right after you hear someone''s name.</div>', 2, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'My name is...', N'Words you use to say your name', N'my NAYM iz', N'My name is Daniel.', NULL),
  (@lesson, N'What is your name?', N'A question to ask someone''s name', N'wot iz yor NAYM', N'Hello! What is your name?', NULL),
  (@lesson, N'Nice to meet you', N'Polite words when you meet someone for the first time', N'nys tu MEET yoo', N'Nice to meet you, Amy.', NULL),
  (@lesson, N'I am from...', N'Words to say your country or city', N'eye am FROM', N'I am from Malaysia.', NULL),
  (@lesson, N'I am a student', N'Words to say that you study at a school or university', N'eye am a STYOO-dent', N'I am a student at APU.', NULL),
  (@lesson, N'Where are you from?', N'A question about someone''s country', N'wair ar yoo FROM', N'Where are you from?', NULL),
  (@lesson, N'Friend', N'A person you know well and like', N'frend', N'Ben is my friend.', NULL),
  (@lesson, N'Family', N'Your parents, brothers, sisters and relatives', N'FAM-uh-lee', N'My family is very kind.', NULL);
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Numbers 1 to 10', N'<p>Numbers help you with prices, times, phone numbers and dates. Learn one to ten first. Bigger numbers are built from these.</p><div class="tip"><strong>Tip:</strong> Practise by counting things around you: one pen, two cups, three books.</div>', 3, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'One', N'The number 1', N'wun', N'I have one brother.', NULL),
  (@lesson, N'Two', N'The number 2', N'too', N'There are two cats here.', NULL),
  (@lesson, N'Three', N'The number 3', N'three', N'She has three books.', NULL),
  (@lesson, N'Four', N'The number 4', N'for', N'We have four chairs.', NULL),
  (@lesson, N'Five', N'The number 5', N'fyv', N'I have five pens.', NULL),
  (@lesson, N'Six', N'The number 6', N'siks', N'Class starts at six o''clock.', NULL),
  (@lesson, N'Seven', N'The number 7', N'SEV-en', N'There are seven days in a week.', NULL),
  (@lesson, N'Eight', N'The number 8', N'ayt', N'He has eight apples.', NULL),
  (@lesson, N'Nine', N'The number 9', N'nyn', N'The bus comes at nine.', NULL),
  (@lesson, N'Ten', N'The number 10', N'ten', N'I can count to ten.', NULL);
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Food and Drink', N'<p>You will use food words every day: at home, in a cafe or in a restaurant. Learn the names of simple foods and drinks, and a word to say that you like them.</p><div class="tip"><strong>Tip:</strong> Say <em>please</em> when you order and <em>thank you</em> when you get your food.</div>', 4, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Water', N'A clear drink that everyone needs', N'WAW-ter', N'Can I have a glass of water, please?', NULL),
  (@lesson, N'Rice', N'Small white grains cooked as food', N'rys', N'I eat rice every day.', NULL),
  (@lesson, N'Bread', N'Baked food made from flour', N'bred', N'I would like bread and butter.', NULL),
  (@lesson, N'Chicken', N'Meat from a chicken', N'CHIK-in', N'The chicken is hot.', NULL),
  (@lesson, N'Fish', N'An animal from the sea or a river, also food', N'fish', N'We have fish for dinner.', NULL),
  (@lesson, N'Coffee', N'A hot brown drink', N'KOF-ee', N'Coffee, please.', NULL),
  (@lesson, N'Tea', N'A hot drink made from leaves', N'tee', N'Would you like some tea?', NULL),
  (@lesson, N'Delicious', N'Tastes very good', N'dih-LISH-us', N'This food is delicious!', NULL);
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Getting Around', N'<p>Asking for directions is one of the most useful skills when you travel. Start with <strong>Excuse me</strong>, then ask <strong>Where is...?</strong> and listen for <em>left</em>, <em>right</em> and <em>straight</em>.</p><div class="tip"><strong>Tip:</strong> If you do not understand, say <em>Can you say that again, please?</em></div>', 5, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Where is...?', N'A question to find a place', N'wair iz', N'Where is the station?', NULL),
  (@lesson, N'Left', N'The side opposite to right', N'left', N'Turn left at the shop.', NULL),
  (@lesson, N'Right', N'The side opposite to left', N'ryt', N'The bank is on your right.', NULL),
  (@lesson, N'Straight', N'Going forward with no turns', N'strayt', N'Go straight for two minutes.', NULL),
  (@lesson, N'Bus', N'A large vehicle that carries many people', N'bus', N'I take the bus to school.', NULL),
  (@lesson, N'Train', N'A long vehicle that runs on rails', N'trayn', N'The train is late today.', NULL),
  (@lesson, N'Excuse me', N'Polite words to get someone''s attention', N'ik-SKYOOZ mee', N'Excuse me, where is the toilet?', NULL),
  (@lesson, N'Help', N'To make something easier for someone', N'help', N'Can you help me, please?', NULL);

SELECT @lang = LanguageID FROM Languages WHERE LanguageCode = N'ms-MY';
INSERT INTO Courses (LanguageID, Title, Description, Level, IsPublished) VALUES (@lang, N'Malay for Beginners', N'Start speaking Bahasa Melayu with greetings, introductions, numbers, food and directions. Pronunciation guides and example sentences in every lesson.', N'A1', 1);
SET @course = SCOPE_IDENTITY();
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Greetings', N'<p>Malay greetings use <strong>selamat</strong>, which means ''safe'' or ''blessed'', followed by the time of day. Malay is spoken in Malaysia, Brunei and Singapore, and the greetings are friendly and easy to pronounce.</p><p>Say <strong>selamat tinggal</strong> if you are the one leaving, and <strong>selamat jalan</strong> to someone who is leaving.</p><div class="tip"><strong>Tip:</strong> Malay is read just as it is written. Each letter has a steady sound, so you can start reading aloud quickly.</div>', 1, 1, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Selamat pagi', N'Good morning', N'suh-LAH-mat PAH-gee', N'Selamat pagi, cikgu!', N'Good morning, teacher!'),
  (@lesson, N'Selamat petang', N'Good afternoon or good evening', N'suh-LAH-mat puh-TAHNG', N'Selamat petang, Encik Ali.', N'Good afternoon, Mr Ali.'),
  (@lesson, N'Selamat malam', N'Good night or good evening', N'suh-LAH-mat MAH-lam', N'Selamat malam, Puan.', N'Good night, madam.'),
  (@lesson, N'Apa khabar?', N'How are you?', N'AH-pah KHAH-bar', N'Apa khabar, Siti?', N'How are you, Siti?'),
  (@lesson, N'Khabar baik', N'I am fine', N'KHAH-bar BA-eek', N'Khabar baik, terima kasih.', N'I am fine, thank you.'),
  (@lesson, N'Terima kasih', N'Thank you', N'tuh-REE-mah KAH-seeh', N'Terima kasih banyak!', N'Thank you very much!'),
  (@lesson, N'Sama-sama', N'You are welcome', N'SAH-mah SAH-mah', N'Sama-sama, saya gembira dapat membantu.', N'You are welcome, I am happy to help.'),
  (@lesson, N'Selamat tinggal', N'Goodbye (said by the person leaving)', N'suh-LAH-mat TING-gal', N'Selamat tinggal, jumpa lagi.', N'Goodbye, see you again.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Introducing Yourself', N'<p><strong>Saya</strong> means ''I'' and <strong>anda</strong> means ''you''. Both are polite in any situation. To say your name, put <strong>Nama saya</strong> before it.</p><div class="tip"><strong>Tip:</strong> Malay verbs and nouns do not change for tense or plural, so sentences are short and simple to build.</div>', 2, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Nama saya...', N'My name is...', N'NAH-mah SAH-yah', N'Nama saya Aisha.', N'My name is Aisha.'),
  (@lesson, N'Siapa nama anda?', N'What is your name?', N'see-AH-pah NAH-mah AHN-dah', N'Hai! Siapa nama anda?', N'Hi! What is your name?'),
  (@lesson, N'Saya', N'I or me', N'SAH-yah', N'Saya seorang pelajar.', N'I am a student.'),
  (@lesson, N'Anda', N'You (polite)', N'AHN-dah', N'Anda dari mana?', N'Where are you from?'),
  (@lesson, N'Pelajar', N'Student', N'puh-LAH-jar', N'Mereka semua pelajar.', N'They are all students.'),
  (@lesson, N'Saya berasal dari...', N'I come from...', N'SAH-yah buh-RAH-sal DAH-ree', N'Saya berasal dari Malaysia.', N'I come from Malaysia.'),
  (@lesson, N'Senang berjumpa dengan anda', N'Nice to meet you', N'suh-NAHNG ber-JOOM-pah DUH-ngan AHN-dah', N'Senang berjumpa dengan anda, Ben.', N'Nice to meet you, Ben.'),
  (@lesson, N'Keluarga', N'Family', N'kuh-LOO-ar-gah', N'Keluarga saya besar.', N'My family is big.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Numbers 1 to 10', N'<p>Malay numbers are regular and easy to learn. When you count objects you usually add a word for the kind of thing, such as <strong>orang</strong> for people, <strong>ekor</strong> for animals and <strong>buah</strong> for large things.</p><div class="tip"><strong>Tip:</strong> Prices in Malaysia are in <em>ringgit</em>. Practise saying prices aloud, like <em>sepuluh ringgit</em>.</div>', 3, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Satu', N'One', N'SAH-too', N'Saya ada satu abang.', N'I have one older brother.'),
  (@lesson, N'Dua', N'Two', N'DOO-ah', N'Dua ekor kucing.', N'Two cats.'),
  (@lesson, N'Tiga', N'Three', N'TEE-gah', N'Tiga buah buku.', N'Three books.'),
  (@lesson, N'Empat', N'Four', N'UHM-pat', N'Empat biji telur.', N'Four eggs.'),
  (@lesson, N'Lima', N'Five', N'LEE-mah', N'Dia ada lima orang adik.', N'He has five younger siblings.'),
  (@lesson, N'Enam', N'Six', N'UH-nam', N'Enam jam lagi.', N'Six more hours.'),
  (@lesson, N'Tujuh', N'Seven', N'TOO-jooh', N'Tujuh hari dalam seminggu.', N'Seven days in a week.'),
  (@lesson, N'Lapan', N'Eight', N'LAH-pan', N'Lapan pelajar di dalam kelas.', N'Eight students in the class.'),
  (@lesson, N'Sembilan', N'Nine', N'sum-BEE-lan', N'Sembilan biji epal.', N'Nine apples.'),
  (@lesson, N'Sepuluh', N'Ten', N'suh-POO-looh', N'Sepuluh ringgit sahaja.', N'Only ten ringgit.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Food and Drink', N'<p>Food is a big part of Malaysian life. Learn these words to order a meal at a stall or restaurant. <strong>Sedap</strong> is the word every cook loves to hear.</p><div class="tip"><strong>Tip:</strong> To order, say <em>Saya mahu...</em> (I want...) or the more polite <em>Boleh saya minta...?</em> (May I ask for...?)</div>', 4, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Air', N'Water', N'AH-eer', N'Saya mahu segelas air.', N'I want a glass of water.'),
  (@lesson, N'Nasi', N'Rice', N'NAH-see', N'Saya makan nasi setiap hari.', N'I eat rice every day.'),
  (@lesson, N'Roti', N'Bread', N'ROH-tee', N'Roti ini masih panas.', N'This bread is still hot.'),
  (@lesson, N'Ayam', N'Chicken', N'AH-yam', N'Ayam goreng sangat sedap.', N'Fried chicken is very tasty.'),
  (@lesson, N'Ikan', N'Fish', N'EE-kan', N'Kami makan ikan malam ini.', N'We are eating fish tonight.'),
  (@lesson, N'Kopi', N'Coffee', N'KOH-pee', N'Satu kopi, tolong.', N'One coffee, please.'),
  (@lesson, N'Teh', N'Tea', N'teh (like "bet")', N'Saya suka teh ais.', N'I like iced tea.'),
  (@lesson, N'Sedap', N'Delicious', N'SUH-dap', N'Makanan ini sedap!', N'This food is delicious!');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Getting Around', N'<p>To find your way, start with <strong>maaf</strong> (excuse me), then ask <strong>Di mana...?</strong> and listen for <strong>kiri</strong>, <strong>kanan</strong> and <strong>terus</strong>.</p><div class="tip"><strong>Tip:</strong> People in Malaysia are usually happy to help. Smile and say <em>terima kasih</em> after you get directions.</div>', 5, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'Di mana...?', N'Where is...?', N'dee MAH-nah', N'Di mana stesen bas?', N'Where is the bus station?'),
  (@lesson, N'Kiri', N'Left', N'KEE-ree', N'Belok kiri di sana.', N'Turn left over there.'),
  (@lesson, N'Kanan', N'Right', N'KAH-nan', N'Bank itu di sebelah kanan.', N'The bank is on the right.'),
  (@lesson, N'Terus', N'Straight on', N'TUH-roos', N'Jalan terus dua minit.', N'Walk straight for two minutes.'),
  (@lesson, N'Bas', N'Bus', N'bas', N'Saya naik bas ke sekolah.', N'I take the bus to school.'),
  (@lesson, N'Kereta api', N'Train', N'kuh-RAY-tah AH-pee', N'Kereta api lewat hari ini.', N'The train is late today.'),
  (@lesson, N'Maaf', N'Excuse me or sorry', N'MAH-af', N'Maaf, di mana tandas?', N'Excuse me, where is the toilet?'),
  (@lesson, N'Tolong', N'Please help or help', N'TOH-long', N'Boleh tolong saya?', N'Can you help me?');

SELECT @lang = LanguageID FROM Languages WHERE LanguageCode = N'zh-CN';
INSERT INTO Courses (LanguageID, Title, Description, Level, IsPublished) VALUES (@lang, N'Mandarin for Beginners', N'Learn Mandarin Chinese with characters, pinyin and tone practice. Greetings, introductions, numbers, food and directions, with spoken examples.', N'A1', 1);
SET @course = SCOPE_IDENTITY();
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Greetings', N'<p>Mandarin is a tonal language. The same sound can mean different things depending on the tone. <strong>Pinyin</strong> writes the sounds with letters, and the mark above each vowel shows the tone.</p><ul><li><strong>ā</strong> first tone: high and flat</li><li><strong>á</strong> second tone: rising</li><li><strong>ǎ</strong> third tone: dips down, then up</li><li><strong>à</strong> fourth tone: falling sharply</li></ul><div class="tip"><strong>Tip:</strong> Listen first, then repeat. Press Listen on each card and copy the tone you hear.</div>', 1, 1, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'你好', N'Hello', N'nǐ hǎo', N'你好，我是安娜。', N'Hello, I am Anna.'),
  (@lesson, N'早上好', N'Good morning', N'zǎo shang hǎo', N'早上好，老师！', N'Good morning, teacher!'),
  (@lesson, N'下午好', N'Good afternoon', N'xià wǔ hǎo', N'下午好，大家。', N'Good afternoon, everyone.'),
  (@lesson, N'晚上好', N'Good evening', N'wǎn shang hǎo', N'晚上好，李先生。', N'Good evening, Mr Li.'),
  (@lesson, N'你好吗？', N'How are you?', N'nǐ hǎo ma', N'你好吗？我很好。', N'How are you? I am fine.'),
  (@lesson, N'谢谢', N'Thank you', N'xiè xie', N'谢谢你的帮助。', N'Thank you for your help.'),
  (@lesson, N'不客气', N'You are welcome', N'bú kè qi', N'不客气，这是小事。', N'You are welcome, it is nothing.'),
  (@lesson, N'再见', N'Goodbye', N'zài jiàn', N'再见，明天见！', N'Goodbye, see you tomorrow!');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Introducing Yourself', N'<p>The verb <strong>是</strong> (shì) works like ''to be''. To say your name use <strong>我叫</strong> (wǒ jiào). Mandarin has no plural or past endings, so sentences stay short.</p><div class="tip"><strong>Tip:</strong> <em>你好</em> is friendly, but for an older person or a teacher you can say <em>您好</em> (nín hǎo) to be more polite.</div>', 2, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'我', N'I or me', N'wǒ', N'我是学生。', N'I am a student.'),
  (@lesson, N'你', N'You', N'nǐ', N'你是老师吗？', N'Are you a teacher?'),
  (@lesson, N'我叫...', N'My name is...', N'wǒ jiào', N'我叫小明。', N'My name is Xiaoming.'),
  (@lesson, N'你叫什么名字？', N'What is your name?', N'nǐ jiào shén me míng zi', N'你好！你叫什么名字？', N'Hello! What is your name?'),
  (@lesson, N'很高兴认识你', N'Nice to meet you', N'hěn gāo xìng rèn shi nǐ', N'很高兴认识你，小红。', N'Nice to meet you, Xiaohong.'),
  (@lesson, N'我是...', N'I am...', N'wǒ shì', N'我是马来西亚人。', N'I am Malaysian.'),
  (@lesson, N'学生', N'Student', N'xué sheng', N'他们都是学生。', N'They are all students.'),
  (@lesson, N'家人', N'Family members', N'jiā rén', N'我爱我的家人。', N'I love my family.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Numbers 1 to 10', N'<p>Mandarin numbers are very regular. Learn one to ten and you can build up to ninety-nine: eleven is ten-one (十一) and twenty is two-ten (二十).</p><div class="tip"><strong>Tip:</strong> When you talk about two things, say <em>两</em> (liǎng) instead of 二: <em>两个人</em> (two people).</div>', 3, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'一', N'One', N'yī', N'我有一个哥哥。', N'I have one older brother.'),
  (@lesson, N'二', N'Two', N'èr', N'二月很短。', N'February is short.'),
  (@lesson, N'三', N'Three', N'sān', N'我有三本书。', N'I have three books.'),
  (@lesson, N'四', N'Four', N'sì', N'这里有四把椅子。', N'There are four chairs here.'),
  (@lesson, N'五', N'Five', N'wǔ', N'现在五点了。', N'It is five o''clock now.'),
  (@lesson, N'六', N'Six', N'liù', N'他六岁了。', N'He is six years old.'),
  (@lesson, N'七', N'Seven', N'qī', N'一周有七天。', N'A week has seven days.'),
  (@lesson, N'八', N'Eight', N'bā', N'我们班有八个学生。', N'There are eight students in our class.'),
  (@lesson, N'九', N'Nine', N'jiǔ', N'我九点上课。', N'My class starts at nine.'),
  (@lesson, N'十', N'Ten', N'shí', N'我数到十。', N'I count to ten.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Food and Drink', N'<p>Food words are some of the most useful you will learn. In Mandarin, <strong>好吃</strong> (hǎo chī) literally means ''good to eat''. To ask politely for something, add <strong>请</strong> (qǐng, ''please'') at the start.</p><div class="tip"><strong>Tip:</strong> Say <em>请给我...</em> (qǐng gěi wǒ..., ''Please give me...'') when you order.</div>', 4, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'水', N'Water', N'shuǐ', N'我想喝水。', N'I want to drink water.'),
  (@lesson, N'米饭', N'Rice', N'mǐ fàn', N'我每天吃米饭。', N'I eat rice every day.'),
  (@lesson, N'面包', N'Bread', N'miàn bāo', N'这个面包很软。', N'This bread is soft.'),
  (@lesson, N'鸡肉', N'Chicken', N'jī ròu', N'我喜欢鸡肉。', N'I like chicken.'),
  (@lesson, N'鱼', N'Fish', N'yú', N'今晚我们吃鱼。', N'We are eating fish tonight.'),
  (@lesson, N'咖啡', N'Coffee', N'kā fēi', N'请给我一杯咖啡。', N'One coffee, please.'),
  (@lesson, N'茶', N'Tea', N'chá', N'你想喝茶吗？', N'Would you like some tea?'),
  (@lesson, N'好吃', N'Delicious', N'hǎo chī', N'这个菜很好吃！', N'This dish is delicious!');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Getting Around', N'<p>To ask for directions, start with <strong>对不起</strong> (duì bu qǐ) and then ask <strong>...在哪里？</strong> (zài nǎ lǐ) after the place name. Listen for <strong>左</strong>, <strong>右</strong> and <strong>直走</strong>.</p><div class="tip"><strong>Tip:</strong> Learn to recognise 出口 (chū kǒu, exit) and 入口 (rù kǒu, entrance). You will see them in many places.</div>', 5, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'哪里', N'Where', N'nǎ lǐ', N'厕所在哪里？', N'Where is the toilet?'),
  (@lesson, N'左', N'Left', N'zuǒ', N'请向左转。', N'Please turn left.'),
  (@lesson, N'右', N'Right', N'yòu', N'银行在右边。', N'The bank is on the right.'),
  (@lesson, N'直走', N'Go straight', N'zhí zǒu', N'直走两分钟。', N'Go straight for two minutes.'),
  (@lesson, N'公共汽车', N'Bus', N'gōng gòng qì chē', N'我坐公共汽车上学。', N'I take the bus to school.'),
  (@lesson, N'火车', N'Train', N'huǒ chē', N'火车今天晚点了。', N'The train is late today.'),
  (@lesson, N'对不起', N'Excuse me or sorry', N'duì bu qǐ', N'对不起，请问车站在哪里？', N'Excuse me, where is the station?'),
  (@lesson, N'帮助', N'Help', N'bāng zhù', N'你能帮助我吗？', N'Can you help me?');

SELECT @lang = LanguageID FROM Languages WHERE LanguageCode = N'ja-JP';
INSERT INTO Courses (LanguageID, Title, Description, Level, IsPublished) VALUES (@lang, N'Japanese for Beginners', N'Begin Japanese with essential phrases, simple numbers, food words and directions. Every word includes romaji so you can read along while you listen.', N'A1', 1);
SET @course = SCOPE_IDENTITY();
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Greetings', N'<p>Japanese has no single ''hello'' for the whole day, so you choose the greeting that matches the time. Every word in this course includes <strong>romaji</strong> (Japanese written with English letters) to help you read it.</p><div class="tip"><strong>Tip:</strong> A small bow is polite when you greet someone in Japan.</div>', 1, 1, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'こんにちは', N'Hello or good afternoon', N'konnichiwa', N'こんにちは、田中さん。', N'Hello, Mr Tanaka.'),
  (@lesson, N'おはようございます', N'Good morning', N'ohayou gozaimasu', N'おはようございます、先生。', N'Good morning, teacher.'),
  (@lesson, N'こんばんは', N'Good evening', N'konbanwa', N'こんばんは、みなさん。', N'Good evening, everyone.'),
  (@lesson, N'おやすみなさい', N'Good night', N'oyasuminasai', N'おやすみなさい、また明日。', N'Good night, see you tomorrow.'),
  (@lesson, N'ありがとうございます', N'Thank you', N'arigatou gozaimasu', N'手伝ってくれて、ありがとうございます。', N'Thank you for helping me.'),
  (@lesson, N'どういたしまして', N'You are welcome', N'douitashimashite', N'いいえ、どういたしまして。', N'No, you are welcome.'),
  (@lesson, N'さようなら', N'Goodbye', N'sayounara', N'さようなら、また会いましょう。', N'Goodbye, let us meet again.'),
  (@lesson, N'お元気ですか', N'How are you?', N'ogenki desu ka', N'お元気ですか。はい、元気です。', N'How are you? I am fine.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Introducing Yourself', N'<p>To introduce yourself in Japanese, say <strong>はじめまして</strong> first, then your name, then <strong>よろしくお願いします</strong>. Add <strong>です</strong> (desu) to the end of a sentence to make it polite.</p><div class="tip"><strong>Tip:</strong> Say <em>わたしは...です</em> (watashi wa ... desu) for ''I am ...''. The small word は is read ''wa'' here.</div>', 2, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'わたし', N'I or me', N'watashi', N'わたしは学生です。', N'I am a student.'),
  (@lesson, N'わたしの名前は...です', N'My name is...', N'watashi no namae wa ... desu', N'わたしの名前はアイシャです。', N'My name is Aisha.'),
  (@lesson, N'お名前は何ですか', N'What is your name?', N'onamae wa nan desu ka', N'はじめまして。お名前は何ですか。', N'Nice to meet you. What is your name?'),
  (@lesson, N'はじめまして', N'Nice to meet you (first meeting)', N'hajimemashite', N'はじめまして、ベンです。', N'Nice to meet you, I am Ben.'),
  (@lesson, N'よろしくお願いします', N'Please treat me well (said when meeting)', N'yoroshiku onegaishimasu', N'どうぞ、よろしくお願いします。', N'Pleased to meet you.'),
  (@lesson, N'...から来ました', N'I come from...', N'kara kimashita', N'マレーシアから来ました。', N'I am from Malaysia.'),
  (@lesson, N'学生', N'Student', N'gakusei', N'彼は大学の学生です。', N'He is a university student.'),
  (@lesson, N'家族', N'Family', N'kazoku', N'家族は四人です。', N'There are four people in my family.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Numbers 1 to 10', N'<p>Japanese numbers one to ten are written with simple kanji. Four can be <strong>yon</strong> or <strong>shi</strong>, and seven can be <strong>nana</strong> or <strong>shichi</strong>. Use <em>yon</em> and <em>nana</em> when you count, because they are easier to hear.</p><div class="tip"><strong>Tip:</strong> Japanese uses counting words. Small objects use <em>つ</em>: <em>ひとつ</em>, <em>ふたつ</em>, <em>みっつ</em>.</div>', 3, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'一', N'One', N'ichi', N'りんごを一つください。', N'One apple, please.'),
  (@lesson, N'二', N'Two', N'ni', N'二人で行きます。', N'The two of us will go.'),
  (@lesson, N'三', N'Three', N'san', N'三時に会いましょう。', N'Let us meet at three o''clock.'),
  (@lesson, N'四', N'Four', N'yon', N'四月は春です。', N'April is spring.'),
  (@lesson, N'五', N'Five', N'go', N'五分待ってください。', N'Please wait five minutes.'),
  (@lesson, N'六', N'Six', N'roku', N'六時に起きます。', N'I wake up at six.'),
  (@lesson, N'七', N'Seven', N'nana', N'一週間は七日です。', N'A week has seven days.'),
  (@lesson, N'八', N'Eight', N'hachi', N'八時に学校へ行きます。', N'I go to school at eight.'),
  (@lesson, N'九', N'Nine', N'kyuu', N'九時に寝ます。', N'I go to bed at nine.'),
  (@lesson, N'十', N'Ten', N'juu', N'十まで数えます。', N'I count up to ten.');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Food and Drink', N'<p>Add <strong>ください</strong> (kudasai) after a thing to ask for it politely: <em>水をください</em> means ''Water, please''. To say you like something, use <strong>が好きです</strong> (ga suki desu).</p><div class="tip"><strong>Tip:</strong> Before a meal Japanese people say <em>いただきます</em> (itadakimasu), and after a meal <em>ごちそうさまでした</em> (gochisousama deshita).</div>', 4, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'水', N'Water', N'mizu', N'水をください。', N'Water, please.'),
  (@lesson, N'ご飯', N'Rice or a meal', N'gohan', N'ご飯を食べます。', N'I eat rice.'),
  (@lesson, N'パン', N'Bread', N'pan', N'朝はパンを食べます。', N'I eat bread in the morning.'),
  (@lesson, N'鶏肉', N'Chicken', N'toriniku', N'鶏肉のカレーを食べます。', N'I eat chicken curry.'),
  (@lesson, N'魚', N'Fish', N'sakana', N'魚が好きです。', N'I like fish.'),
  (@lesson, N'コーヒー', N'Coffee', N'koohii', N'コーヒーをお願いします。', N'Coffee, please.'),
  (@lesson, N'お茶', N'Tea', N'ocha', N'お茶を飲みますか。', N'Would you like some tea?'),
  (@lesson, N'おいしい', N'Delicious', N'oishii', N'これはおいしいです！', N'This is delicious!');
INSERT INTO Lessons (CourseID, Title, Content, LessonOrder, IsFreeSample, IsPublished) VALUES (@course, N'Getting Around', N'<p>Start with <strong>すみません</strong> to get someone''s attention, then ask <strong>...はどこですか</strong> (... wa doko desu ka). Listen for <strong>左</strong> (left), <strong>右</strong> (right) and <strong>まっすぐ</strong> (straight).</p><div class="tip"><strong>Tip:</strong> Train stations in Japan have signs in English too, but knowing 出口 (deguchi, exit) will save you time.</div>', 5, 0, 1);
SET @lesson = SCOPE_IDENTITY();
INSERT INTO VocabularyItems (LessonID, Word, Translation, Pronunciation, ExampleSentence, ExampleTranslation) VALUES
  (@lesson, N'どこ', N'Where', N'doko', N'トイレはどこですか。', N'Where is the toilet?'),
  (@lesson, N'左', N'Left', N'hidari', N'左に曲がってください。', N'Please turn left.'),
  (@lesson, N'右', N'Right', N'migi', N'銀行は右にあります。', N'The bank is on the right.'),
  (@lesson, N'まっすぐ', N'Straight ahead', N'massugu', N'まっすぐ行ってください。', N'Please go straight.'),
  (@lesson, N'バス', N'Bus', N'basu', N'バスで学校へ行きます。', N'I go to school by bus.'),
  (@lesson, N'電車', N'Train', N'densha', N'電車は少し遅れています。', N'The train is a little late.'),
  (@lesson, N'すみません', N'Excuse me or sorry', N'sumimasen', N'すみません、駅はどこですか。', N'Excuse me, where is the station?'),
  (@lesson, N'助けて', N'Help', N'tasukete', N'助けてください。', N'Please help me.');

COMMIT TRANSACTION;
