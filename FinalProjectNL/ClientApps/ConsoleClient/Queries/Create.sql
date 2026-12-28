---------------------------------------------------------------------
-- 1. טבלאות עזר (ללא תלות בטבלאות אחרות)
---------------------------------------------------------------------
CREATE TABLE ProgramTypesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProgramName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(100) NULL
);

CREATE TABLE TrainingStagesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StageName NVARCHAR(50) NOT NULL UNIQUE,
    StageOrder INT NOT NULL UNIQUE,
    RequiredSuccessRate FLOAT NOT NULL DEFAULT 0
);

CREATE TABLE EventOutcomesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OutcomeName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE EventTypesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL UNIQUE
);

---------------------------------------------------------------------
-- 2. טבלת האב לכל האנשים במערכת
---------------------------------------------------------------------
CREATE TABLE PeopleTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    BirthDate DATE NOT NULL
);

---------------------------------------------------------------------
-- 3. טבלאות הבנים של PeopleTbl: תלמידים ומשתמשים
--    לכל טבלה אוטו-נמברינג משלה + PersonId ייחודי
---------------------------------------------------------------------
CREATE TABLE StudentsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CurrentProgramId INT NULL,
    CurrentStageId INT NULL,
    RecommendedStageId INT NULL,
    ProgramStartDate DATETIME NOT NULL DEFAULT GETDATE(),
    RemovalHoursPerDay INT NOT NULL DEFAULT 0,
    IntervalMinutes INT NOT NULL DEFAULT 60,
    CONSTRAINT FK_Students_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id),
    CONSTRAINT FK_Students_Program FOREIGN KEY (CurrentProgramId) REFERENCES ProgramTypesTbl(Id),
    CONSTRAINT FK_Students_CurrentStage FOREIGN KEY (CurrentStageId) REFERENCES TrainingStagesTbl(Id),
    CONSTRAINT FK_Students_RecommendedStage FOREIGN KEY (RecommendedStageId) REFERENCES TrainingStagesTbl(Id)
);

CREATE TABLE UsersTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Pasword NVARCHAR(100) NOT NULL, -- בכוונה Pasword כדי להימנע ממילה שמורה ב-SQL
    Phone NVARCHAR(20) NULL,
    CONSTRAINT FK_Users_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

----------------------------------------------------------------------
-- 4. טבלאות התפקידים (בנים של PeopleTbl)
--    לכל טבלה אוטו-נמברינג משלה + PersonId ייחודי
---------------------------------------------------------------------
CREATE TABLE CoordinatorsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Coordinators_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

CREATE TABLE TeachersTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Teachers_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

CREATE TABLE AssistantsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Assistants_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

CREATE TABLE TherapistsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Therapists_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

CREATE TABLE ParentsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonId INT NOT NULL UNIQUE,
    CONSTRAINT FK_Parents_People FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

---------------------------------------------------------------------
-- 5. טבלת קישור: StudentPersonsTbl (שיוך Student ל-Person)
---------------------------------------------------------------------
CREATE TABLE StudentPersonsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    PersonId INT NOT NULL,
    RelationType NVARCHAR(50) NOT NULL,
    CONSTRAINT UQ_StudentPersons_Student_Person UNIQUE (StudentId, PersonId),
    CONSTRAINT FK_StudentPersons_Student FOREIGN KEY (StudentId) REFERENCES StudentsTbl(Id),
    CONSTRAINT FK_StudentPersons_Person FOREIGN KEY (PersonId) REFERENCES PeopleTbl(Id)
);

---------------------------------------------------------------------
-- 6. טבלת אירועי גמילה: ToiletEventsTbl
---------------------------------------------------------------------
CREATE TABLE ToiletEventsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    ReportedById INT NOT NULL,
    OutcomeId INT NOT NULL,
    EventTypeId INT NOT NULL,
    EventTime DATETIME NOT NULL DEFAULT GETDATE(),
    IsInitiatedByChild BIT NOT NULL DEFAULT 0,
    IsAtSchool BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Events_Student FOREIGN KEY (StudentId) REFERENCES StudentsTbl(Id),
    CONSTRAINT FK_Events_ReportedBy FOREIGN KEY (ReportedById) REFERENCES UsersTbl(Id),
    CONSTRAINT FK_Events_Outcome FOREIGN KEY (OutcomeId) REFERENCES EventOutcomesTbl(Id),
    CONSTRAINT FK_Events_EventType FOREIGN KEY (EventTypeId) REFERENCES EventTypesTbl(Id)
);