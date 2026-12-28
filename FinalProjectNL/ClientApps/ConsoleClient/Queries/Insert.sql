---------------------------------------------------------------------
-- 1. הכנסת נתונים לטבלאות העזר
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
(N'הצלחה בשירותים'),
(N'פספוס'),
(N'לקיחה ללא עשייה');

INSERT INTO EventTypesTbl (TypeName) VALUES
(N'שתן'),
(N'צואה'),
(N'ללא');

---------------------------------------------------------------------
-- 2. הכנסת אנשים ל-PeopleTbl ושמירת המזהים
---------------------------------------------------------------------
DECLARE @StudentPersonId INT,
        @CoordinatorPersonId INT,
        @TeacherPersonId INT,
        @AssistantPersonId INT,
        @TherapistPersonId INT,
        @ParentPersonId INT;

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'דניאל', N'כהן', '2018-05-12');
SET @StudentPersonId = SCOPE_IDENTITY();

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'שרה', N'לוי', '1985-03-20');
SET @CoordinatorPersonId = SCOPE_IDENTITY();

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'מיכל', N'אברהם', '1990-08-15');
SET @TeacherPersonId = SCOPE_IDENTITY();

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'רונית', N'מזרחי', '1994-11-02');
SET @AssistantPersonId = SCOPE_IDENTITY();

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'תמר', N'שלום', '1989-07-10');
SET @TherapistPersonId = SCOPE_IDENTITY();

INSERT INTO PeopleTbl (FirstName, LastName, BirthDate) VALUES (N'יוסי', N'כהן', '1988-01-30');
SET @ParentPersonId = SCOPE_IDENTITY();

---------------------------------------------------------------------
-- 3. הכנסת תלמיד ושימור ה-StudentId החדש שנוצר
---------------------------------------------------------------------
DECLARE @StudentId INT;

INSERT INTO StudentsTbl (PersonId, CurrentProgramId, CurrentStageId, RecommendedStageId, ProgramStartDate, RemovalHoursPerDay, IntervalMinutes)
VALUES (@StudentPersonId, 1, 2, NULL, DATEADD(DAY, -30, GETDATE()), 4, 60);
SET @StudentId = SCOPE_IDENTITY();

---------------------------------------------------------------------
-- 4. הכנסת משתמשים ל-UsersTbl ושמירת ה-UserId החדשים
---------------------------------------------------------------------
DECLARE @CoordinatorUserId INT,
        @TeacherUserId INT,
        @AssistantUserId INT,
        @TherapistUserId INT,
        @ParentUserId INT;

INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@CoordinatorPersonId, N'sara_coord',   N'123456', N'050-1111111');
SET @CoordinatorUserId = SCOPE_IDENTITY();

INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@TeacherPersonId,     N'michal_teach', N'123456', N'050-2222222');
SET @TeacherUserId = SCOPE_IDENTITY();

INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@AssistantPersonId,   N'ronit_assist', N'123456', N'050-3333333');
SET @AssistantUserId = SCOPE_IDENTITY();

INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@TherapistPersonId,   N'tamar_therap', N'123456', N'050-5555555');
SET @TherapistUserId = SCOPE_IDENTITY();

INSERT INTO UsersTbl (PersonId, Username, Pasword, Phone) VALUES (@ParentPersonId,      N'yossi_parent', N'123456', N'050-4444444');
SET @ParentUserId = SCOPE_IDENTITY();

---------------------------------------------------------------------
-- 5. שיוך התפקידים לפי PersonId (מתוך PeopleTbl)
---------------------------------------------------------------------
INSERT INTO CoordinatorsTbl (PersonId) VALUES (@CoordinatorPersonId);
INSERT INTO TeachersTbl (PersonId)     VALUES (@TeacherPersonId);
INSERT INTO AssistantsTbl (PersonId)   VALUES (@AssistantPersonId);
INSERT INTO TherapistsTbl (PersonId)   VALUES (@TherapistPersonId);
INSERT INTO ParentsTbl (PersonId)      VALUES (@ParentPersonId);

---------------------------------------------------------------------
-- 6. קישורים בין התלמיד (StudentsTbl.Id) לאנשים (PeopleTbl.Id)
---------------------------------------------------------------------
INSERT INTO StudentPersonsTbl (StudentId, PersonId, RelationType) VALUES
(@StudentId, @CoordinatorPersonId, N'רכזת'),
(@StudentId, @TeacherPersonId,     N'מחנכת'),
(@StudentId, @AssistantPersonId,   N'סייעת'),
(@StudentId, @TherapistPersonId,   N'מטפלת'),
(@StudentId, @ParentPersonId,      N'אבא');

---------------------------------------------------------------------
-- 7. הכנסת אירועי גמילה לדוגמה (StudentId ו-ReportedById מ-UsersTbl)
---------------------------------------------------------------------
INSERT INTO ToiletEventsTbl (StudentId, ReportedById, OutcomeId, EventTypeId, EventTime, IsInitiatedByChild, IsAtSchool) VALUES
(@StudentId, @TeacherUserId,   1, 1, DATEADD(HOUR, -26, GETDATE()), 0, 1),
(@StudentId, @AssistantUserId, 1, 1, DATEADD(HOUR, -24, GETDATE()), 1, 1),
(@StudentId, @ParentUserId,    1, 1, DATEADD(HOUR, -18, GETDATE()), 1, 0),
(@StudentId, @AssistantUserId, 2, 1, DATEADD(HOUR, -5,  GETDATE()), 0, 1),
(@StudentId, @ParentUserId,    1, 2, DATEADD(HOUR, -14, GETDATE()), 1, 0),
(@StudentId, @AssistantUserId, 3, 3, DATEADD(HOUR, -3,  GETDATE()), 0, 1);