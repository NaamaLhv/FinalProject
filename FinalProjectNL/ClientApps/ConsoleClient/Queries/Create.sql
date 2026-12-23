-- 1. יצירת טבלאות עזר וסטטוסים (יורשות מ-BaseEntity)

-- סוגי תוכניות (תוכנית גמילה / תוכנית שירותים)
CREATE TABLE ProgramTypesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProgramName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500) NULL
);

-- 7 שלבי ההתפתחות לפי מודל בית איזי שפירא
CREATE TABLE TrainingStagesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StageName NVARCHAR(50) NOT NULL,
    StageOrder INT NOT NULL,
    RequiredSuccessRate FLOAT NOT NULL DEFAULT 0
);

-- סוג תיעוד בטבלה השבועית (הצלחה בשירותים / פספוס / לקיחה ללא עשייה)
CREATE TABLE EventOutcomesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OutcomeName NVARCHAR(100) NOT NULL
);

-- סוג יציאה (שתן / צואה / ללא)
CREATE TABLE EventTypesTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL
);

---------------------------------------------------------------------
-- 2. היררכיית אנשים, תלמידים ומשתמשים (Table-Per-Type - TPT)

-- טבלת העל: כל האנשים במערכת (תלמידים, צוות והורים)
CREATE TABLE PeopleTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    BirthDate DATE NOT NULL
);

-- טבלת תלמידים (קשר 1:1 עם PeopleTbl)
CREATE TABLE StudentsTbl (
    Id INT PRIMARY KEY,
    CurrentProgramId INT NULL,
    CurrentStageId INT NULL,
    RecommendedStageId INT NULL,
    ProgramStartDate DATE NOT NULL,
    RemovalHoursPerDay INT NOT NULL DEFAULT 0,
    IntervalMinutes INT NOT NULL DEFAULT 60,
    CONSTRAINT FK_Students_People FOREIGN KEY (Id) REFERENCES PeopleTbl(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Students_ProgramType FOREIGN KEY (CurrentProgramId) REFERENCES ProgramTypesTbl(Id),
    CONSTRAINT FK_Students_CurrentStage FOREIGN KEY (CurrentStageId) REFERENCES TrainingStagesTbl(Id),
    CONSTRAINT FK_Students_RecommendedStage FOREIGN KEY (RecommendedStageId) REFERENCES TrainingStagesTbl(Id)
);

-- טבלת משתמשי מערכת מתחברים (קשר 1:1 עם PeopleTbl)
CREATE TABLE UsersTbl (
    Id INT PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Pasword NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20) NULL,
    CONSTRAINT FK_Users_People FOREIGN KEY (Id) REFERENCES PeopleTbl(Id) ON DELETE CASCADE
);

-- טבלאות תפקידי משתמשים (קשר 1:1 עם UsersTbl)
CREATE TABLE CoordinatorsTbl (
    Id INT PRIMARY KEY,
    CONSTRAINT FK_Coordinators_Users FOREIGN KEY (Id) REFERENCES UsersTbl(Id) ON DELETE CASCADE
);

CREATE TABLE TeachersTbl (
    Id INT PRIMARY KEY,
    CONSTRAINT FK_Teachers_Users FOREIGN KEY (Id) REFERENCES UsersTbl(Id) ON DELETE CASCADE
);

CREATE TABLE AssistantsTbl (
    Id INT PRIMARY KEY,
    CONSTRAINT FK_Assistants_Users FOREIGN KEY (Id) REFERENCES UsersTbl(Id) ON DELETE CASCADE
);

CREATE TABLE TherapistsTbl (
    Id INT PRIMARY KEY,
    CONSTRAINT FK_Therapists_Users FOREIGN KEY (Id) REFERENCES UsersTbl(Id) ON DELETE CASCADE
);

CREATE TABLE ParentsTbl (
    Id INT PRIMARY KEY,
    CONSTRAINT FK_Parents_Users FOREIGN KEY (Id) REFERENCES UsersTbl(Id) ON DELETE CASCADE
);

---------------------------------------------------------------------
-- 3. טבלאות קישור ואירועים

-- טבלת קישור (N:M) עצמית דרך PeopleTbl (מחליפה את StudentAssignment)
CREATE TABLE PersonRelationsTbl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentPersonId INT NOT NULL,
    SupporterPersonId INT NOT NULL,
    RelationType NVARCHAR(100) NULL, -- למשל: "אמא", "מחנכת", "מרפאה בעיסוק"
    CONSTRAINT FK_PersonRelations_Student FOREIGN KEY (StudentPersonId) REFERENCES PeopleTbl(Id),
    CONSTRAINT FK_PersonRelations_Supporter FOREIGN KEY (SupporterPersonId) REFERENCES PeopleTbl(Id)
);

-- יומן מעקב אירועי גמילה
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