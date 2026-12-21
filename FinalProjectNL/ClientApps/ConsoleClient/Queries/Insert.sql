---------------------------------------------------------------------
-- 1. נתוני בסיס לטבלאות העזר (אם עדיין לא הוזנו)
---------------------------------------------------------------------
INSERT INTO ProgramTypesTbl (ProgramName, Description) VALUES
(N'תוכנית גמילה', N'תוכנית הכוללת הורדת חיתול בשעות היום והגברת מודעות לצרכים'),
(N'תוכנית שירותים', N'תוכנית מובנית עם חיתול, המבוססת על לקיחה קבועה לשירותים לפי זמנים');

INSERT INTO TrainingStagesTbl (StageName, StageOrder, RequiredSuccessRate) VALUES
(N'ילד עם חיתול', 1, 0),
(N'ילד ללא חיתול', 2, 0),
(N'ילד מאומן', 3, 85),
(N'ילד בתהליכי מעבר', 4, 90),
(N'ילד גמול ביום', 5, 95),
(N'ילד עצמאי ביום', 6, 98),
(N'ילד גמול בלילה', 7, 100);

INSERT INTO EventOutcomesTbl (OutcomeName) VALUES
(N'הצלחה בשירותים'),   -- Id = 1
(N'פספוס'),            -- Id = 2
(N'לקיחה ללא עשייה');  -- Id = 3

INSERT INTO EventTypesTbl (TypeName) VALUES
(N'שתן'),   -- Id = 1
(N'צואה'),  -- Id = 2
(N'ללא');   -- Id = 3

---------------------------------------------------------------------
-- 2. יצירת אנשים (PeopleTbl) – כולל תפיסת ה-Id לכל אחד ב-TPT
---------------------------------------------------------------------
-- הוספת תלמיד (Id = 1)
INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'דניאל', N'כהן', '2018-05-12');
DECLARE @StudentId INT = SCOPE_IDENTITY();

-- הוספת רכזת (Id = 2)
INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'שרה', N'לוי', '1985-03-20');
DECLARE @CoordinatorId INT = SCOPE_IDENTITY();

-- הוספת מורה (Id = 3)
INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'מיכל', N'אברהם', '1990-08-15');
DECLARE @TeacherId INT = SCOPE_IDENTITY();

-- הוספת סייעת (Id = 4)
INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'רונית', N'מזרחי', '1994-11-02');
DECLARE @AssistantId INT = SCOPE_IDENTITY();

-- הוספת הורה (Id = 5)
INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'יוסי', N'כהן', '1988-01-30');
DECLARE @ParentId INT = SCOPE_IDENTITY();

---------------------------------------------------------------------
-- 3. מילוי טבלאות הבנים לפי היררכיית TPT
---------------------------------------------------------------------
-- תלמיד ב"תוכנית גמילה" (1), בשלב "ילד ללא חיתול" (2)
INSERT INTO StudentsTbl (Id, CurrentProgramId, CurrentStageId, RecommendedStageId, ProgramStartDate, RemovalHoursPerDay, IntervalMinutes)
VALUES (@StudentId, 1, 2, NULL, DATEADD(DAY, -30, GETDATE()), 4, 60);

-- משתמשים מתחברים (עם שם העמודה Pasword כפי שבקובץ)
INSERT INTO UsersTbl (Id, Username, Pasword, Phone) VALUES
(@CoordinatorId, N'sara_coord', N'123456', N'050-1111111'),
(@TeacherId,     N'michal_teach', N'123456', N'050-2222222'),
(@AssistantId,   N'ronit_assist', N'123456', N'050-3333333'),
(@ParentId,      N'yossi_parent', N'123456', N'050-4444444');

-- שיוך לטבלאות התפקידים
INSERT INTO CoordinatorsTbl (Id) VALUES (@CoordinatorId);
INSERT INTO TeachersTbl (Id)     VALUES (@TeacherId);
INSERT INTO AssistantsTbl (Id)   VALUES (@AssistantId);
INSERT INTO ParentsTbl (Id)      VALUES (@ParentId);

---------------------------------------------------------------------
-- 4. קישור התלמיד לצוות ולהורה (PersonRelationsTbl)
---------------------------------------------------------------------
INSERT INTO PersonRelationsTbl (StudentPersonId, SupporterPersonId, RelationType) VALUES
(@StudentId, @CoordinatorId, N'רכזת'),
(@StudentId, @TeacherId,     N'מחנכת'),
(@StudentId, @AssistantId,   N'סייעת'),
(@StudentId, @ParentId,      N'אבא');

---------------------------------------------------------------------
-- 5. הזנת אירועי גמילה לדוגמה (ToiletEventsTbl)
-- התוצאה כאן תאפשר לך לבדוק את נוסחאות בית איזי שפירא:
-- * הצלחות שתן: 4 | פספוס שתן: 1 -> 80% הצלחה בשתן
-- * סך לקיחות לשירותים (הצלחות + ללא עשייה): 5 + 1 = 6
---------------------------------------------------------------------
INSERT INTO ToiletEventsTbl (StudentId, ReportedById, OutcomeId, ExcretionTypeId, EventTime, IsInitiatedByChild, IsAtSchool) VALUES
-- הצלחה בשירותים - שתן (בבית הספר, מורה/סייעת)
(@StudentId, @TeacherId,   1, 1, DATEADD(HOUR, -26, GETDATE()), 0, 1),
(@StudentId, @AssistantId, 1, 1, DATEADD(HOUR, -24, GETDATE()), 1, 1),
-- הצלחה בשירותים - שתן (בבית, אבא)
(@StudentId, @ParentId,    1, 1, DATEADD(HOUR, -18, GETDATE()), 1, 0),
(@StudentId, @ParentId,    1, 1, DATEADD(HOUR, -16, GETDATE()), 0, 0),
-- פספוס - שתן (בבית הספר)
(@StudentId, @AssistantId, 2, 1, DATEADD(HOUR, -5,  GETDATE()), 0, 1),
-- הצלחה בשירותים - צואה (בבית)
(@StudentId, @ParentId,    1, 2, DATEADD(HOUR, -14, GETDATE()), 1, 0),
-- לקיחה ללא עשייה (סוג יציאה: ללא)
(@StudentId, @AssistantId, 3, 3, DATEADD(HOUR, -3,  GETDATE()), 0, 1);
