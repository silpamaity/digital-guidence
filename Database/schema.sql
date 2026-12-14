IF DB_ID(N'DigitalGuidanceDB') IS NULL
    CREATE DATABASE DigitalGuidanceDB;
GO
USE DigitalGuidanceDB;
GO

-- Core student profile and assessment tables.
CREATE TABLE dbo.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Age INT NULL CHECK (Age IS NULL OR Age BETWEEN 13 AND 100),
    Gender NVARCHAR(30) NULL,
    CurrentClass NVARCHAR(50) NULL,
    PreferredStream NVARCHAR(30) NULL,
    AcademicInterests NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Questions (
    QuestionID INT IDENTITY(1,1) PRIMARY KEY,
    QuestionText NVARCHAR(500) NOT NULL
);

CREATE TABLE dbo.Options (
    OptionID INT IDENTITY(1,1) PRIMARY KEY,
    QuestionID INT NOT NULL REFERENCES dbo.Questions(QuestionID),
    OptionText NVARCHAR(300) NOT NULL,
    StreamName NVARCHAR(30) NOT NULL CHECK (StreamName IN ('Arts','Science','Commerce','Vocational')),
    Score INT NOT NULL CHECK (Score > 0)
);

CREATE TABLE dbo.QuizResults (
    ResultID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES dbo.Users(UserID),
    ArtsScore INT NOT NULL,
    ScienceScore INT NOT NULL,
    CommerceScore INT NOT NULL,
    VocationalScore INT NOT NULL,
    RecommendedStream NVARCHAR(30) NOT NULL,
    TakenOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Colleges contain location coordinates; courses belong to one college.
CREATE TABLE dbo.Colleges (
    CollegeID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Location NVARCHAR(150) NOT NULL,
    Facilities NVARCHAR(500) NOT NULL,
    IsGovernment BIT NOT NULL DEFAULT 1,
    Latitude FLOAT NOT NULL,
    Longitude FLOAT NOT NULL
);

CREATE TABLE dbo.Courses (
    CourseID INT IDENTITY(1,1) PRIMARY KEY,
    CollegeID INT NOT NULL REFERENCES dbo.Colleges(CollegeID),
    CourseName NVARCHAR(150) NOT NULL,
    Stream NVARCHAR(30) NOT NULL,
    CutOffPercentage DECIMAL(5,2) NOT NULL,
    EligibilityCriteria NVARCHAR(300) NOT NULL
);

CREATE TABLE dbo.CareerPaths (
    PathID INT IDENTITY(1,1) PRIMARY KEY,
    CourseID INT NOT NULL UNIQUE REFERENCES dbo.Courses(CourseID),
    Industries NVARCHAR(500) NOT NULL,
    GovExams NVARCHAR(500) NOT NULL,
    HigherStudies NVARCHAR(500) NOT NULL
);

CREATE TABLE dbo.Notifications (
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    DeadlineDate DATE NOT NULL,
    TargetAudience NVARCHAR(50) NOT NULL
);
GO

-- Ten balanced quiz questions, each with one option for each stream.
INSERT dbo.Questions (QuestionText) VALUES
('Which activity sounds most interesting to you?'),
('What kind of problem do you enjoy solving?'),
('Which school task do you look forward to most?'),
('How would you prefer to spend a free afternoon?'),
('Which subject area makes you most curious?'),
('What role would you choose for a group project?'),
('Which achievement would make you proudest?'),
('What would you like to learn next?'),
('Which workplace appeals to you most?'),
('What kind of impact do you hope to make?');

INSERT dbo.Options (QuestionID, OptionText, StreamName, Score) VALUES
(1,'Writing a story or discussing society','Arts',2),(1,'Running an experiment','Science',2),(1,'Planning a budget or business idea','Commerce',2),(1,'Building or repairing something','Vocational',2),
(2,'Understanding people and culture','Arts',2),(2,'Finding evidence and patterns','Science',2),(2,'Managing money and resources','Commerce',2),(2,'Solving a practical hands-on task','Vocational',2),
(3,'Debate, literature or history','Arts',2),(3,'Laboratory or mathematics work','Science',2),(3,'Economics or entrepreneurship','Commerce',2),(3,'Designing or using tools','Vocational',2),
(4,'Visiting a museum or cultural event','Arts',2),(4,'Exploring nature or technology','Science',2),(4,'Following markets or a startup','Commerce',2),(4,'Making or fixing an object','Vocational',2),
(5,'Languages, history and human behaviour','Arts',2),(5,'Living systems and the universe','Science',2),(5,'Trade, accounting and finance','Commerce',2),(5,'Applied skills and technology','Vocational',2),
(6,'Presenting and shaping the message','Arts',2),(6,'Researching and testing ideas','Science',2),(6,'Organising costs and schedules','Commerce',2),(6,'Creating a working prototype','Vocational',2),
(7,'Publishing work that changes perspectives','Arts',2),(7,'Discovering how something works','Science',2),(7,'Growing a sustainable business','Commerce',2),(7,'Mastering a useful practical skill','Vocational',2),
(8,'A new language or creative medium','Arts',2),(8,'Coding, biology or physics','Science',2),(8,'Marketing, accounting or economics','Commerce',2),(8,'Electrical, design or craft skills','Vocational',2),
(9,'A school, media or cultural organisation','Arts',2),(9,'A laboratory, clinic or technology team','Science',2),(9,'A company, bank or public office','Commerce',2),(9,'A workshop, studio or field site','Vocational',2),
(10,'Helping communities understand each other','Arts',2),(10,'Improving health or the environment','Science',2),(10,'Making organisations fair and effective','Commerce',2),(10,'Delivering practical solutions locally','Vocational',2);

INSERT dbo.Colleges (Name, Location, Facilities, IsGovernment, Latitude, Longitude) VALUES
('Presidency University','Kolkata, West Bengal','Library, laboratories, hostels, sports',1,22.5776,88.3639),
('Bethune College','Kolkata, West Bengal','Library, laboratories, auditorium, sports',1,22.5848,88.3630),
('Asutosh College','Kolkata, West Bengal','Library, laboratories, computer centre, sports',1,22.5314,88.3432),
('Scottish Church College','Kolkata, West Bengal','Library, laboratories, chapel, sports',1,22.5728,88.3652),
('Maulana Azad College','Kolkata, West Bengal','Library, laboratories, computer centre',1,22.5630,88.3523),
('Surendranath College','Kolkata, West Bengal','Library, laboratories, seminar halls, sports',1,22.5810,88.3690);

INSERT dbo.Courses (CollegeID, CourseName, Stream, CutOffPercentage, EligibilityCriteria) VALUES
(1,'B.A. English','Arts',75,'10+2 pass; merit subject requirements apply'),
(1,'B.Sc. Physics','Science',80,'10+2 with Physics and Mathematics'),
(2,'B.A. History','Arts',70,'10+2 pass; merit subject requirements apply'),
(2,'B.Sc. Zoology','Science',78,'10+2 with Biology'),
(3,'B.Com. Accounting and Finance','Commerce',72,'10+2 pass; Mathematics preferred'),
(3,'B.Sc. Computer Science','Science',82,'10+2 with Mathematics'),
(4,'B.A. Political Science','Arts',68,'10+2 pass'),
(4,'B.Com.','Commerce',70,'10+2 pass'),
(5,'B.Sc. Mathematics','Science',78,'10+2 with Mathematics'),
(5,'B.A. Sociology','Arts',67,'10+2 pass'),
(6,'B.Com.','Commerce',69,'10+2 pass'),
(6,'B.Voc. Geographic Information Systems','Vocational',70,'10+2 pass with Geography preferred');

INSERT dbo.CareerPaths (CourseID, Industries, GovExams, HigherStudies) VALUES
(1,'Publishing, media, education','UPSC, WBCS, SSC','M.A. English, journalism'),
(2,'Research, energy, education','UPSC, WBCS, GATE','M.Sc. Physics, research'),
(3,'Heritage, research, education','UPSC, WBCS, SSC','M.A. History, archaeology'),
(4,'Healthcare, research, conservation','UPSC, WBCS, CSIR-NET','M.Sc. Zoology, biotechnology'),
(5,'Banking, accounting, finance','IBPS, SBI PO, SSC CGL','M.Com., MBA, CA'),
(6,'Software, IT, analytics','SSC, banking IT, state PSC','M.Sc. Computer Science, MCA'),
(7,'Public policy, media, civil services','UPSC, WBCS, SSC','M.A. Political Science, law'),
(8,'Banking, audit, business','IBPS, SBI PO, SSC CGL','M.Com., MBA, CA'),
(9,'Data, education, research','UPSC, WBCS, IIT JAM','M.Sc. Mathematics, statistics'),
(10,'Social services, research, education','UPSC, WBCS, social welfare exams','M.A. Sociology, social work'),
(11,'Finance, commerce, administration','IBPS, SBI PO, SSC CGL','M.Com., MBA, CA'),
(12,'Environment, planning, mapping','UPSC, WBCS, state PSC','M.Sc. Geography, GIS');

-- Dates are relative to the setup day, so sample notices are always upcoming.
INSERT dbo.Notifications (Title, Description, DeadlineDate, TargetAudience) VALUES
('State undergraduate admission portal opens','Review college choices and prepare your documents.',DATEADD(day,12,CAST(GETDATE() AS date)),'Class 12'),
('Swami Vivekananda scholarship application','Check eligibility and submit the online application.',DATEADD(day,25,CAST(GETDATE() AS date)),'All'),
('National scholarship renewal deadline','Complete renewal and upload academic records.',DATEADD(day,5,CAST(GETDATE() AS date)),'All'),
('CUET undergraduate registration closes','Confirm selected papers and submit your application.',DATEADD(day,18,CAST(GETDATE() AS date)),'Class 12'),
('WBCS preliminary examination notice','Read the official notice for schedule and eligibility.',DATEADD(day,40,CAST(GETDATE() AS date)),'Graduates'),
('College document verification window','Keep original certificates ready for verification.',DATEADD(day,7,CAST(GETDATE() AS date)),'Class 12'),
('Minority scholarship application deadline','Submit the application before the portal closes.',DATEADD(day,31,CAST(GETDATE() AS date)),'All'),
('Career and course counselling week','Book a free guidance session at your preferred college.',DATEADD(day,3,CAST(GETDATE() AS date)),'All');
GO
