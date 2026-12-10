-- =====================================================================
-- FreelancePlatform - SQLite database schema and initial data
-- =====================================================================
-- Converted from the SQL Server script Database\FreelancePlatformDB.sql
-- (kept in the project for reference only - it is not used by the app).
--
-- This script is embedded in FreelancePlatform.exe and is executed
-- automatically by Database.Initialize() the first time the application
-- runs (when Database\FreelancePlatform.db does not exist yet).
-- It runs inside a single transaction. It is NOT run again afterwards,
-- so existing data is never duplicated.
--
-- Type mapping used:
--   INT IDENTITY(1,1)  -> INTEGER PRIMARY KEY AUTOINCREMENT
--   varchar(n)         -> VARCHAR(n) + CHECK (length(...) <= n)
--   decimal(10,2)      -> DECIMAL(10,2)   (read back as System.Decimal)
--   datetime           -> DATETIME        (stored as 'yyyy-MM-dd HH:mm:ss.fff')
--   DEFAULT getdate()  -> DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime'))
--
-- Text comparison:
--   Users.UserName and Users.Email use COLLATE NOCASE, so they are unique
--   and compared case-insensitively (same as the SQL Server default).
--   Users.Password uses the default (BINARY) collation, so the password
--   comparison at login is case-sensitive.
--
-- Foreign keys are enforced on every connection ("Foreign Keys=True"
-- in the connection string built by Data\Database.cs).
-- =====================================================================

CREATE TABLE Users (
    UserId      INTEGER PRIMARY KEY AUTOINCREMENT,
    UserName    VARCHAR(50)  NOT NULL COLLATE NOCASE CHECK (length(UserName) <= 50),
    Password    VARCHAR(255) NOT NULL CHECK (length(Password) <= 255),
    Email       VARCHAR(100) NOT NULL COLLATE NOCASE CHECK (length(Email) <= 100),
    FullName    VARCHAR(100) NOT NULL CHECK (length(FullName) <= 100),
    PhoneNumber VARCHAR(20)  NULL     CHECK (PhoneNumber IS NULL OR length(PhoneNumber) <= 20),
    UserType    VARCHAR(20)  NOT NULL CHECK (UserType IN ('Client','Freelancer')),
    CONSTRAINT UQ_Users_UserName UNIQUE (UserName),
    CONSTRAINT UQ_Users_Email    UNIQUE (Email)
);

CREATE TABLE Clients (
    ClientId    INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId      INTEGER NOT NULL,
    CompanyName VARCHAR(150) NULL CHECK (CompanyName IS NULL OR length(CompanyName) <= 150),
    Address     VARCHAR(300) NULL CHECK (Address IS NULL OR length(Address) <= 300),
    CONSTRAINT UQ_Clients_UserId UNIQUE (UserId),
    CONSTRAINT FK_Clients_Users FOREIGN KEY (UserId) REFERENCES Users (UserId)
);

CREATE TABLE Freelancers (
    FreelancerId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId       INTEGER NOT NULL,
    Bio          VARCHAR(500) NULL CHECK (Bio IS NULL OR length(Bio) <= 500),
    Expertise    VARCHAR(200) NULL CHECK (Expertise IS NULL OR length(Expertise) <= 200),
    Interests    VARCHAR(200) NULL CHECK (Interests IS NULL OR length(Interests) <= 200),
    CONSTRAINT UQ_Freelancers_UserId UNIQUE (UserId),
    CONSTRAINT FK_Freelancers_Users FOREIGN KEY (UserId) REFERENCES Users (UserId)
);

CREATE TABLE Skills (
    SkillId          INTEGER PRIMARY KEY AUTOINCREMENT,
    SkillName        VARCHAR(100) NOT NULL CHECK (length(SkillName) <= 100),
    Category         VARCHAR(100) NULL CHECK (Category IS NULL OR length(Category) <= 100),
    ProficiencyLevel VARCHAR(50)  NULL CHECK (ProficiencyLevel IS NULL OR length(ProficiencyLevel) <= 50)
);

CREATE TABLE FreelancerSkills (
    FreelancerId INTEGER NOT NULL,
    SkillId      INTEGER NOT NULL,
    PRIMARY KEY (FreelancerId, SkillId),
    FOREIGN KEY (FreelancerId) REFERENCES Freelancers (FreelancerId),
    FOREIGN KEY (SkillId)      REFERENCES Skills (SkillId)
);

CREATE TABLE Projects (
    ProjectId   INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId    INTEGER NOT NULL,
    Title       VARCHAR(150)  NOT NULL CHECK (length(Title) <= 150),
    Description VARCHAR(1000) NOT NULL CHECK (length(Description) <= 1000),
    Budget      DECIMAL(10,2) NOT NULL,
    Deadline    DATETIME      NOT NULL,
    DatePosted  DATETIME      NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime')),
    Status      VARCHAR(30)   NULL DEFAULT 'Available' CHECK (Status IS NULL OR length(Status) <= 30),
    FOREIGN KEY (ClientId) REFERENCES Clients (ClientId)
);

CREATE TABLE ProjectSkills (
    ProjectId INTEGER NOT NULL,
    SkillId   INTEGER NOT NULL,
    CONSTRAINT PK_ProjectSkills PRIMARY KEY (ProjectId, SkillId),
    CONSTRAINT FK_ProjectSkills_Projects FOREIGN KEY (ProjectId) REFERENCES Projects (ProjectId),
    CONSTRAINT FK_ProjectSkills_Skills   FOREIGN KEY (SkillId)   REFERENCES Skills (SkillId)
);

CREATE TABLE Proposals (
    ProposalId              INTEGER PRIMARY KEY AUTOINCREMENT,
    FreelancerId            INTEGER NOT NULL,
    ProjectId               INTEGER NOT NULL,
    ProposedAmount          DECIMAL(10,2) NOT NULL,
    ProposalMessage         VARCHAR(1000) NULL CHECK (ProposalMessage IS NULL OR length(ProposalMessage) <= 1000),
    EstimatedCompletionDate DATETIME NULL,
    SubmissionDate          DATETIME NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime')),
    Status                  VARCHAR(30) NULL DEFAULT 'Pending' CHECK (Status IS NULL OR length(Status) <= 30),
    FOREIGN KEY (FreelancerId) REFERENCES Freelancers (FreelancerId),
    FOREIGN KEY (ProjectId)    REFERENCES Projects (ProjectId)
);

CREATE TABLE ProjectAssignments (
    AssignmentId       INTEGER PRIMARY KEY AUTOINCREMENT,
    ProposalId         INTEGER NOT NULL,
    ProjectId          INTEGER NOT NULL,
    FreelancerId       INTEGER NOT NULL,
    AssignedDate       DATETIME NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime')),
    StartDate          DATETIME NULL,
    AgreedAmount       DECIMAL(10,2) NULL,
    AgreedDeadline     DATETIME NULL,
    CompletionDate     DATETIME NULL,
    ProgressPercentage INTEGER NULL DEFAULT 0,
    Status             VARCHAR(30) NULL DEFAULT 'Ongoing' CHECK (Status IS NULL OR length(Status) <= 30),
    CONSTRAINT UQ_ProjectAssignments_ProposalId UNIQUE (ProposalId),
    CONSTRAINT UQ_ProjectAssignments_ProjectId  UNIQUE (ProjectId),
    CONSTRAINT CK_ProjectAssignments_Progress CHECK (ProgressPercentage >= 0 AND ProgressPercentage <= 100),
    FOREIGN KEY (FreelancerId) REFERENCES Freelancers (FreelancerId),
    FOREIGN KEY (ProjectId)    REFERENCES Projects (ProjectId),
    FOREIGN KEY (ProposalId)   REFERENCES Proposals (ProposalId)
);

CREATE TABLE Reviews (
    ReviewId     INTEGER PRIMARY KEY AUTOINCREMENT,
    AssignmentId INTEGER NOT NULL,
    ClientId     INTEGER NOT NULL,
    FreelancerId INTEGER NOT NULL,
    Rating       INTEGER NOT NULL,
    Comment      VARCHAR(1000) NULL CHECK (Comment IS NULL OR length(Comment) <= 1000),
    ReviewDate   DATETIME NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime')),
    CONSTRAINT UQ_Reviews_AssignmentId UNIQUE (AssignmentId),
    CONSTRAINT CK_Reviews_Rating CHECK (Rating >= 1 AND Rating <= 5),
    FOREIGN KEY (AssignmentId) REFERENCES ProjectAssignments (AssignmentId),
    FOREIGN KEY (ClientId)     REFERENCES Clients (ClientId),
    FOREIGN KEY (FreelancerId) REFERENCES Freelancers (FreelancerId)
);

CREATE TABLE Portfolios (
    PortfolioId  INTEGER PRIMARY KEY AUTOINCREMENT,
    FreelancerId INTEGER NOT NULL,
    Title        VARCHAR(150) NULL CHECK (Title IS NULL OR length(Title) <= 150),
    Description  VARCHAR(500) NULL CHECK (Description IS NULL OR length(Description) <= 500),
    LastUpdated  DATETIME NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%f','now','localtime')),
    CONSTRAINT UQ_Portfolios_FreelancerId UNIQUE (FreelancerId),
    FOREIGN KEY (FreelancerId) REFERENCES Freelancers (FreelancerId)
);

CREATE TABLE PortfolioItems (
    PortfolioItemId INTEGER PRIMARY KEY AUTOINCREMENT,
    PortfolioId     INTEGER NOT NULL,
    Title           VARCHAR(150) NOT NULL CHECK (length(Title) <= 150),
    Description     VARCHAR(500) NULL CHECK (Description IS NULL OR length(Description) <= 500),
    ProjectUrl      VARCHAR(500) NULL CHECK (ProjectUrl IS NULL OR length(ProjectUrl) <= 500),
    CompletionDate  DATETIME NULL,
    FOREIGN KEY (PortfolioId) REFERENCES Portfolios (PortfolioId) ON DELETE CASCADE
);

-- =====================================================================
-- EXISTING DATA (copied exactly from Database\FreelancePlatformDB.sql)
-- Inserted parent tables first so that every foreign key is satisfied.
-- =====================================================================
INSERT INTO Users (UserId, UserName, Password, Email, FullName, PhoneNumber, UserType) VALUES
 (1,'aaravMclient','Aarav@123','aarav.mehta@gmail.com','Aarav Mehta','9876543210','Client'),
 (2,'riyaSfreelancer','Riya@1234','riya.sharma@gmail.com','Riya Sharma','9876501234','Freelancer');
INSERT INTO Clients VALUES (1,1,'AM Tech Solutions','Mumbai, Maharashtra');
INSERT INTO Freelancers VALUES (1,2,'Full stack web developer interested in building responsive and user-friendly web applications.','React and Full Stack Web Development','Web Development, E-Commerce, UI Design');
INSERT INTO Skills VALUES (1,'HTML','Web Development',NULL),(2,'CSS','Web Development',NULL),(3,'JavaScript','Web Development',NULL),(4,'React','Web Development',NULL),(5,'Java','Programming',NULL),(6,'C#','Programming',NULL),(7,'SQL','Database',NULL),(8,'Python','Programming',NULL),(9,'ASP.NET','Web Development',NULL),(10,'MongoDB','Database',NULL),(11,'Node.js','Web Development',NULL),(12,'UI/UX Design','Design',NULL);
INSERT INTO FreelancerSkills VALUES (1,1),(1,2),(1,3),(1,4),(1,5),(1,7);
INSERT INTO Projects VALUES (1,1,'E-Commerce Website Development','Develop a responsive e-commerce website for an electronics store with product listings, shopping cart, user login and checkout functionality.',8000.00,'2026-11-30 00:00:00','2026-10-03 20:22:29.740','Completed');
INSERT INTO ProjectSkills VALUES (1,1),(1,2),(1,3),(1,4),(1,7);
INSERT INTO Proposals VALUES (1,1,1,75000.00,'I can develop the e-commerce website according to the project requirements. I will build a responsive React interface with product listings, shopping cart, user login and checkout functionality.','2026-10-27 00:00:00','2026-10-03 20:31:05.177','Accepted');
INSERT INTO ProjectAssignments VALUES (1,1,1,1,'2026-10-03 20:34:46.420','2026-10-03 20:34:46.420',75000.00,'2026-10-27 00:00:00','2026-10-03 22:33:46.640',100,'Completed');
INSERT INTO Reviews VALUES (0,1,1,1,5,'did nice work, excellent project build just the way i wanted','2026-10-03 22:48:50.030');
INSERT INTO Portfolios VALUES (1,1,'My Portfolio','Freelancer portfolio','2026-10-03 20:33:10.983');
INSERT INTO PortfolioItems VALUES (1,1,'Riya Sharma - Web Development Portfolio','A collection of my web development projects focused on responsive design, React and full stack development.','https://github.com/riyasharma/online-fashion-store','2025-09-15 00:00:00');
