FREELANCE PLATFORM
Analysis, Design and Implementation

Candidate Name: Mugdha Manoj Kamble
Candidate ID: 220690
Qualification: L5 DCCS [Cyber Security]
Unit: Analysis, Design and Implementation


============================================================
PROJECT DESCRIPTION
============================================================

The Freelance Platform is a C# Windows Forms application that uses a
local SQLite database.

The application provides separate functionality for Clients and
Freelancers.

Clients can register and log in, manage their profile, post and edit
projects, view freelancers, review submitted proposals, accept a
proposal, monitor ongoing projects, view completed projects, and
provide ratings and reviews.

Freelancers can register and log in, manage their profile and skills,
manage their portfolio, browse available projects, submit proposals,
view ongoing projects, update project progress, mark projects as
completed, view completed projects, and view reviews.


============================================================
SQL SERVER IS NO LONGER REQUIRED
============================================================

The project was originally built on Microsoft SQL Server. It has been
converted to SQLite.

SQL Server, SQL Server Express, LocalDB and SQL Server Management
Studio (SSMS) are NO LONGER REQUIRED. No database server, service or
manual database setup is needed. The database is a single file that
the application creates and manages by itself.


============================================================
TECHNOLOGIES USED
============================================================

- C# / .NET 10 (target framework: net10.0-windows)
- Windows Forms
- SQLite (embedded, file-based database)
- NuGet package: System.Data.SQLite.Core 1.0.119
  (includes the SQLite engine for Windows x64 and x86)
- Solution file: FreelancePlatform.slnx


============================================================
SOFTWARE REQUIREMENTS
============================================================

- Windows (64-bit or 32-bit, x64/x86 processor)
- Visual Studio 2026 (or a later version that supports .NET 10 and
  .slnx solution files) with the ".NET desktop development" workload
  (this installs the .NET 10 SDK)
- An internet connection the FIRST time the project is built on a
  computer, so Visual Studio can download the NuGet package
  System.Data.SQLite.Core. After that no internet is needed.

Nothing else needs to be installed.


============================================================
HOW TO OPEN AND RUN THE PROJECT
============================================================

1. Extract the complete ZIP file.

2. Open FreelancePlatform.slnx in Visual Studio.

3. Visual Studio restores the NuGet package System.Data.SQLite.Core
   automatically (or right-click the solution and choose
   "Restore NuGet Packages").

4. Select:

   Build > Build Solution

5. Run the application using:

   F5

   or

   Debug > Start Debugging

6. The Welcome screen will open. On the first run the database is
   created automatically (see below).

7. Register a new Client or Freelancer account, or log in with one of
   the existing accounts listed below.


============================================================
DATABASE (SQLITE)
============================================================

Database file:

   <application folder>\Database\FreelancePlatform.db

When running from Visual Studio (Debug) this is:

   FreelancePlatform\bin\Debug\net10.0-windows\Database\FreelancePlatform.db

The path is worked out at runtime from the folder that contains
FreelancePlatform.exe. No computer-specific or user-specific path,
server name or connection setting is used, so the project works on
any Windows computer.

The connection is configured in:

   Data\Database.cs

Foreign key enforcement is switched on for every database connection.


============================================================
AUTOMATIC DATABASE CREATION
============================================================

Every time the application starts, Program.cs calls
Database.Initialize() before the Welcome screen opens:

1. If the Database folder does not exist, it is created.

2. If FreelancePlatform.db does not exist, it is created and the
   script Database\FreelancePlatformDB.SQLite.sql is run. This script
   creates all 12 tables with their primary keys, foreign keys,
   unique constraints, CHECK constraints and default values, and
   inserts the existing data (see below). It runs inside a single
   transaction, so the database is either fully created or not
   created at all.

3. If the database already exists, it is opened and left unchanged.
   Tables are not recreated and data is never duplicated.

The script is embedded inside FreelancePlatform.exe, so it cannot go
missing when the application is copied to another computer.

To reset the database to its original data, close the application
and delete Database\FreelancePlatform.db from the application
folder. It is recreated on the next run.

Project files related to the database:

   Database\FreelancePlatformDB.SQLite.sql
       SQLite schema and initial data (used by the application).

   Database\FreelancePlatform.db
       A ready-made copy of the initial database, supplied for
       viewing in a SQLite tool such as "DB Browser for SQLite".
       The application does not use this copy - it creates its own
       database in its application folder.

   Database\FreelancePlatformDB.sql
       The ORIGINAL SQL Server script, kept for reference only.
       It is not used by the application.


============================================================
EXISTING DATA AND LOGIN ACCOUNTS
============================================================

The database is created with the data from the original SQL Server
database script (unchanged): 2 users, 1 client, 1 freelancer,
12 skills, 1 project, 1 proposal, 1 project assignment, 1 review,
1 portfolio and 1 portfolio item.

Existing login accounts:

   Client:      Username: aaravMclient      Password: Aarav@123
   Freelancer:  Username: riyaSfreelancer   Password: Riya@1234


============================================================
USERNAME AND PASSWORD RULES
============================================================

Usernames:
- Must be unique (checked by the application and by a UNIQUE
  constraint in the database).
- Are NOT case-sensitive: "aaravMclient" and "AARAVMCLIENT" are the
  same username, so a second account with a different letter case
  cannot be created, and the username can be typed in any letter case
  when logging in.
- Must be 4-20 characters, with no spaces, and may contain only
  letters, numbers, underscore (_) and @.

Passwords:
- Must be between 8 and 12 characters long.
- Must contain at least one uppercase letter.
- Must contain at least one lowercase letter.
- ARE case-sensitive at login: the password must be typed exactly as
  it was registered.


============================================================
DATABASE STRUCTURE
============================================================

The SQLite database (Database\FreelancePlatform.db) contains the
following tables.


1. Users
------------------------------------------------------------

Purpose:
Stores the common account information for both Clients and
Freelancers.

Columns:

UserId          - Unique user ID (Primary Key)
FullName        - User's full name
UserName        - Unique username used for login
Email           - User's email address
PhoneNumber     - User's contact number
Password        - User's account password
UserType        - Identifies the user as Client or Freelancer


2. Clients
------------------------------------------------------------

Purpose:
Stores additional profile information for Client users.

Columns:

ClientId        - Unique client ID (Primary Key)
UserId          - Links the client to the Users table
CompanyName     - Client's company name
Address         - Client's address


3. Freelancers
------------------------------------------------------------

Purpose:
Stores additional profile information for Freelancer users.

Columns:

FreelancerId    - Unique freelancer ID (Primary Key)
UserId          - Links the freelancer to the Users table
Bio             - Freelancer biography/profile description
Expertise       - Main area of expertise
Interests       - Freelancer interests


4. Skills
------------------------------------------------------------

Purpose:
Stores the skills that can be associated with freelancers and
projects.

Columns:

SkillId             - Unique skill ID (Primary Key)
SkillName            - Name of the skill
Category             - Category of the skill
ProficiencyLevel     - Skill proficiency level


5. FreelancerSkills
------------------------------------------------------------

Purpose:
Creates the many-to-many relationship between Freelancers and
Skills.

Columns:

FreelancerId    - Links to the Freelancers table
SkillId         - Links to the Skills table

Primary Key:
FreelancerId + SkillId


6. Projects
------------------------------------------------------------

Purpose:
Stores projects posted by Clients.

Columns:

ProjectId       - Unique project ID (Primary Key)
ClientId        - Client who posted the project
Title           - Project title
Description     - Project description
Budget          - Project budget
Deadline        - Project deadline
DatePosted      - Date the project was posted
Status          - Current project status


7. ProjectSkills
------------------------------------------------------------

Purpose:
Stores the skills required for each project and creates the
many-to-many relationship between Projects and Skills.

Columns:

ProjectId       - Links to the Projects table
SkillId         - Links to the Skills table

Primary Key:
ProjectId + SkillId


8. Proposals
------------------------------------------------------------

Purpose:
Stores proposals submitted by Freelancers for available projects.

Columns:

ProposalId                 - Unique proposal ID (Primary Key)
FreelancerId               - Freelancer submitting the proposal
ProjectId                  - Project for which the proposal is submitted
ProposedAmount             - Freelancer's proposed amount
ProposalMessage            - Proposal message
EstimatedCompletionDate    - Proposed completion date
SubmissionDate             - Date the proposal was submitted
Status                     - Proposal status


9. ProjectAssignments
------------------------------------------------------------

Purpose:
Stores project assignments created when a Client accepts a
Freelancer's proposal.

Columns:

AssignmentId          - Unique assignment ID (Primary Key)
ProposalId            - Accepted proposal
ProjectId             - Assigned project
FreelancerId          - Freelancer assigned to the project
AssignedDate          - Date the project was assigned
StartDate             - Project start date
AgreedAmount          - Agreed project amount
AgreedDeadline        - Agreed project deadline
CompletionDate        - Actual completion date
ProgressPercentage    - Current project progress percentage
Status                - Current assignment status


10. Reviews
------------------------------------------------------------

Purpose:
Stores ratings and reviews provided by Clients after projects
have been completed.

Columns:

ReviewId        - Unique review ID (Primary Key)
AssignmentId    - Completed project assignment
ClientId        - Client providing the review
FreelancerId    - Freelancer receiving the review
Rating          - Rating provided by the Client
Comment         - Written review/comment
ReviewDate      - Date the review was submitted


11. Portfolios
------------------------------------------------------------

Purpose:
Stores the main portfolio belonging to a Freelancer.

Columns:

PortfolioId     - Unique portfolio ID (Primary Key)
FreelancerId    - Freelancer who owns the portfolio
Title           - Portfolio title
Description     - Portfolio description
LastUpdated     - Date/time the portfolio was last updated


12. PortfolioItems
------------------------------------------------------------

Purpose:
Stores individual examples of work within a Freelancer's
portfolio.

Columns:

PortfolioItemId - Unique portfolio item ID (Primary Key)
PortfolioId     - Portfolio containing the item
Title           - Portfolio item title
Description     - Description of the work
ProjectUrl      - URL/reference for the project
CompletionDate  - Date the work was completed


============================================================
DATABASE RELATIONSHIPS
============================================================

Important relationships in the database include:

Users -> Clients
Users -> Freelancers

Freelancers -> FreelancerSkills -> Skills

Clients -> Projects
Projects -> ProjectSkills -> Skills

Freelancers -> Proposals
Projects -> Proposals

Proposals -> ProjectAssignments
Projects -> ProjectAssignments
Freelancers -> ProjectAssignments

ProjectAssignments -> Reviews
Clients -> Reviews
Freelancers -> Reviews

Freelancers -> Portfolios
Portfolios -> PortfolioItems


============================================================
SKILLS DATA
============================================================

The Skills table contains predefined skills used when creating
Freelancer profiles and specifying the skills required for Projects.

The exact predefined skill records are stored in:

Database\FreelancePlatformDB.SQLite.sql

These records are inserted automatically when the application
creates the database on its first run.

The Skills table stores the following information for each skill:

SkillId
SkillName
Category
ProficiencyLevel

The application uses these records through the FreelancerSkills and
ProjectSkills tables.


============================================================
MAIN CLIENT FUNCTIONS
============================================================

- Register and Login
- Manage Client Profile
- Post Projects
- Edit Projects
- View Freelancers
- Review Proposals
- Accept Freelancer Proposals
- Monitor Ongoing Projects
- View Completed Projects
- Add Ratings and Reviews


============================================================
MAIN FREELANCER FUNCTIONS
============================================================

- Register and Login
- Manage Freelancer Profile
- Manage Skills and Expertise
- Manage Portfolio and Portfolio Items
- Browse Available Projects
- View Project Details
- Submit Proposals
- View Submitted Proposals
- Manage Ongoing Projects
- Update Project Progress
- Mark Projects as Completed
- View Completed Projects
- View Client Reviews


============================================================
IMPORTANT NOTES
============================================================

- SQL Server and SQL Server Management Studio are not required.

- The database is a single local file (FreelancePlatform.db) that is
  created automatically. No manual database setup is needed.

- No user-specific absolute file path is required by the application.

- If the application folder is read-only, the database cannot be
  created. In that case run the project from a normal writable folder
  (for example Documents or Desktop).

- The bundled SQLite engine supports Windows x64 and x86. Windows on
  ARM devices are not supported by this package version.


============================================================
END OF README
============================================================