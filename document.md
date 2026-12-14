# Digital Guidance Platform

A beginner-friendly guide to the project technology, application workflow, setup, and management of colleges, courses, streams, and deadlines.

## 1. What this application does

Digital Guidance Platform is an ASP.NET Core MVC web application for students exploring higher-education options. It includes:

- A student account with cookie-based sign-in and an editable profile.
- A 10-question aptitude and interest quiz for Arts, Science, Commerce, and Vocational streams.
- A result page that displays each stream score and recommends the highest-scoring stream.
- A course directory connecting degrees with industries, government exams, and higher-study options.
- A government-college directory with course, cut-off, eligibility, and facility details.
- A browser location feature that orders colleges by approximate distance.
- A timeline of future admission, scholarship, and exam dates.
- A student dashboard with course, college, and deadline recommendations.

The platform currently has **no administrator user interface**. College, course, career-path, quiz, and notification data are managed directly in SQL Server Management Studio (SSMS).

## 2. Technology stack

| Area | Technology | How it is used |
|---|---|---|
| Web framework | ASP.NET Core MVC on .NET 8 | Controllers handle requests, models represent data, and Razor views render pages. |
| Language | C# | Application logic, services, controllers, and models. |
| Database | Microsoft SQL Server | Stores users, quiz questions and results, colleges, courses, career paths, and notifications. |
| Database access | ADO.NET with `Microsoft.Data.SqlClient` | `SqlConnection`, `SqlCommand`, `SqlParameter`, `SqlDataAdapter`, and `DataTable`; no Entity Framework or Dapper. |
| UI framework | Bootstrap 5 | Responsive grid, forms, navigation, and basic UI components. |
| Page rendering | Razor / `.cshtml` | Generates HTML from MVC models and view data. |
| Styling | Custom CSS | `wwwroot/css/site.css` defines the theme, responsive design, light animations, and dark mode. |
| Browser behavior | Vanilla JavaScript | Quiz navigation, progress, counters, theme selection, reveal effects, and geolocation. |
| Authentication | ASP.NET Core cookie authentication | Maintains signed-in student sessions. |
| Password storage | PBKDF2 via `Rfc2898DeriveBytes` | Hashes passwords with a cryptographically random salt. |
| Form protection | ASP.NET Core anti-forgery tokens | Protects MVC POST forms from cross-site request forgery. |
| Fonts and icons | Google Fonts and Bootstrap Icons CDNs | Poppins font and location icon. An internet connection is needed to load these CDN assets. |

## 3. Project file structure

```text
DigitalGuidance/
├── Controllers/
│   ├── AccountController.cs          Register, login, logout, and profile actions
│   ├── CareersController.cs          Course and career-path search
│   ├── CollegesController.cs         College filters and distance-sorted results
│   ├── DashboardController.cs        Personalized student dashboard
│   ├── HomeController.cs             Home, privacy, and error actions
│   ├── NotificationsController.cs    Upcoming deadline list
│   └── QuizController.cs             Quiz questions and protected result action
├── Data/
│   └── DatabaseHelper.cs             Shared parameterized ADO.NET helper
├── Database/
│   └── schema.sql                    Database, tables, relationships, and sample data
├── Models/
│   ├── ErrorViewModel.cs             MVC error-page model
│   └── PlatformModels.cs             Database models and page view models
├── Services/
│   ├── CareerService.cs              Course and career-path data queries
│   ├── CollegeService.cs             College queries and Haversine calculation
│   ├── NotificationService.cs        Upcoming and audience-filtered deadlines
│   ├── PasswordHasher.cs             Salted PBKDF2 password hashing
│   ├── QuizService.cs                Quiz retrieval, scoring, and result storage
│   └── UserService.cs                User lookup, registration, and profile updates
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml              Sign-in page
│   │   ├── Profile.cshtml            Profile editor
│   │   └── Register.cshtml           Registration page
│   ├── Careers/
│   │   └── Index.cshtml              Course/career directory
│   ├── Colleges/
│   │   └── Index.cshtml              College directory and filters
│   ├── Dashboard/
│   │   └── Index.cshtml              Student recommendations and deadlines
│   ├── Home/
│   │   ├── Index.cshtml              Landing page
│   │   └── Privacy.cshtml            Privacy page
│   ├── Notifications/
│   │   └── Index.cshtml              Deadline timeline
│   ├── Quiz/
│   │   ├── Index.cshtml              One-question-at-a-time quiz
│   │   └── Result.cshtml             Quiz score chart
│   ├── Shared/
│   │   ├── _Layout.cshtml            Shared navigation, footer, scripts, and styling
│   │   ├── _Layout.cshtml.css        Existing scaffold layout stylesheet
│   │   ├── _ValidationScriptsPartial.cshtml  Client-side form validation
│   │   └── Error.cshtml              Error page
│   ├── _ViewImports.cshtml           Shared Razor imports and tag helpers
│   └── _ViewStart.cshtml             Selects the shared layout
├── wwwroot/
│   ├── css/site.css                  Custom theme, layout, responsive CSS, and animation
│   ├── js/
│   │   ├── colleges.js               Geolocation request and directory reload
│   │   ├── quiz.js                   Quiz question navigation and progress
│   │   └── site.js                   Theme, counter, and reveal interactions
│   ├── lib/                          Existing Bootstrap, jQuery, and validation assets
│   └── favicon.ico                   Existing favicon
├── appsettings.Development.json      Development logging/configuration
├── appsettings.json                 SQL Server connection string and logging
├── DigitalGuidance.csproj           .NET 8 target and SqlClient dependency
└── Program.cs                       MVC, authentication, and service registration
```

## 4. Application and data workflow

### Student registration and sign-in

1. A student submits the registration form.
2. `AccountController` validates the submitted model and checks whether the email is already registered.
3. `PasswordHasher` generates a random salt and stores an encoded PBKDF2 hash; the plain-text password is not stored.
4. `UserService` inserts the student with a parameterized SQL command.
5. Cookie authentication signs the student in. The cookie is configured to expire after 14 days, with sliding renewal.
6. Protected pages use `[Authorize]`; an unauthenticated visitor is redirected to `/Account/Login`.

### Profile and personalized dashboard

Students can set their age, gender, current class, and academic interests in their profile. The dashboard loads the student's preferred stream and uses it to select matching courses and colleges. Upcoming notices match either the student's current class or the `All` audience.

The profile's `AcademicInterests` value is currently a free-text field. It is not a structured location filter.

### Quiz and result

1. The quiz page loads questions and options from `Questions` and `Options`.
2. `wwwroot/js/quiz.js` shows one question at a time and requires a selected answer before continuing.
3. The form submits the selected option IDs to an authorized POST action protected by an anti-forgery token.
4. `QuizService` checks that there is one valid option for each of the 10 questions, totals the stream scores, and selects the highest-scoring stream.
5. The result is inserted into `QuizResults`, and the student's `Users.PreferredStream` is updated.
6. The result page animates a score bar for each stream.

### Course and career lookup

The careers page takes optional course-name and stream filters. `CareerService` queries `Courses` joined with `Colleges` and `CareerPaths`; the page displays the related industries, government exams, and higher-study options.

### College search and “Near me”

1. The directory applies optional location, course, and stream filters.
2. The browser Geolocation API asks the student for permission.
3. If permission is granted, the browser sends latitude and longitude as query parameters.
4. `CollegeService` calculates distance in C# using the Haversine formula and sorts matching colleges from nearest to farthest.

Geolocation requires a secure context, normally HTTPS (localhost is also treated as secure by modern browsers), and user permission. If location access is denied or unavailable, the normal college search remains usable.

### Notifications

The timeline lists notices whose deadlines have not passed. Deadlines within seven days receive an urgent visual style. The dashboard further limits notices to the student's current class and notices targeted to `All`.

## 5. Database overview

Run [`Database/schema.sql`](./Database/schema.sql) once in SSMS to create and seed `DigitalGuidanceDB`.

| Table | Purpose |
|---|---|
| `Users` | Student account, hashed password, and profile information. |
| `Questions` | Quiz question text. |
| `Options` | Answer options associated with a question and stream score. |
| `QuizResults` | One saved stream-score result per quiz submission. |
| `Colleges` | College name, location, facilities, government flag, and coordinates. |
| `Courses` | Courses offered by a college, stream, indicative cut-off, and eligibility. |
| `CareerPaths` | Industries, exams, and further studies for a course. |
| `Notifications` | Admission, scholarship, and exam notices with audience and deadline. |

Primary and foreign keys are defined in the schema. `Options.StreamName` is restricted to `Arts`, `Science`, `Commerce`, or `Vocational`. Each seeded course has one career-path row. The current schema has four explicit quiz score columns (`ArtsScore`, `ScienceScore`, `CommerceScore`, `VocationalScore`).

The provided college cut-offs and seed content are demonstration data. Confirm official college details, current admission criteria, and deadlines before using them as authoritative guidance.

> **Important:** The script checks whether the database exists, but it does not check whether its tables already exist. It is intended for a fresh database. Do not rerun it against a database that already has these tables; doing so will fail when it tries to create existing tables.

## 6. How to run the application

### Prerequisites

- .NET 8 SDK.
- SQL Server Express or another SQL Server instance.
- SSMS (recommended for database setup and editing data).
- Permission for the configured Windows account to connect to SQL Server and use `DigitalGuidanceDB`.

### First-time setup

1. Open SSMS and connect to your SQL Server instance. The checked-in development connection string currently uses `SILPA-PC\SQLEXPRESS`.
2. Open [`Database/schema.sql`](./Database/schema.sql) in SSMS and execute it while connected to that SQL Server instance. The script creates `DigitalGuidanceDB`, all tables, and example data.
3. Check `ConnectionStrings:DefaultConnection` in [`appsettings.json`](./appsettings.json). Its current value is:

   ```text
   Data Source=SILPA-PC\SQLEXPRESS;Initial Catalog=DigitalGuidanceDB;Integrated Security=True;TrustServerCertificate=True
   ```

   Change the server name if your instance is different. `Integrated Security=True` means the Windows identity running the web app must have database access. `TrustServerCertificate=True` is convenient for local development; configure TLS appropriately for deployment.

4. Open a terminal in the project directory and restore packages if required:

   ```powershell
   dotnet restore
   ```

5. Start the application:

   ```powershell
   dotnet watch run
   ```

6. Open the local HTTP/HTTPS address printed by `dotnet watch`. Register a student account before using the dashboard or quiz.

If the application cannot connect, first verify the SQL Server service and instance name, database creation, Windows login permissions, and the connection string. A running website does not necessarily mean the database connection works; pages that query SQL Server need a reachable database.

## 7. Adding a college

There is no admin page in the application today. Add college data directly in SSMS while connected to `DigitalGuidanceDB`.

Coordinates are decimal degrees: latitude must be between -90 and 90; longitude between -180 and 180. Use a verified campus coordinate because “Near me” uses these values for distance sorting.

For a new college and one course, use an explicit transaction so the course is attached to the newly inserted college. Replace the example values with verified data:

```sql
USE DigitalGuidanceDB;
GO

BEGIN TRANSACTION;

DECLARE @CollegeID INT;
DECLARE @CourseID INT;

INSERT dbo.Colleges
    (Name, Location, Facilities, IsGovernment, Latitude, Longitude)
VALUES
    (N'Example Government College', N'Kolkata, West Bengal',
     N'Library, laboratories, sports facilities', 1, 22.5700, 88.3600);

SET @CollegeID = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.Courses
    (CollegeID, CourseName, Stream, CutOffPercentage, EligibilityCriteria)
VALUES
    (@CollegeID, N'B.A. Example Subject', N'Arts', 70.00,
     N'10+2 pass; check the current official admission notice.');

SET @CourseID = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.CareerPaths (CourseID, Industries, GovExams, HigherStudies)
VALUES
    (@CourseID, N'Education, research, public service',
     N'WBCS, UPSC, SSC', N'M.A. in the subject or a related field');

COMMIT TRANSACTION;
GO
```

Notes:

- `IsGovernment` should be `1` for a government college. The directory currently searches government colleges only.
- Add one `Courses` row for every course that the college offers. Each row needs its own `CareerPaths` row if it should show career details.
- `Course.Stream` is currently free text, but use one of the existing stream names so the filters and quiz recommendations can match it.
- The UI reads colleges and courses directly from the database, so new rows appear without a code change.
- For a college with multiple courses, insert the college once, keep its generated `CollegeID`, and insert each course with that ID.

## 8. Adding or changing courses and career paths

An existing college can be given an additional course from SSMS:

```sql
USE DigitalGuidanceDB;
GO

DECLARE @CollegeID INT = 1; -- Replace with the target CollegeID.
DECLARE @CourseID INT;

INSERT dbo.Courses
    (CollegeID, CourseName, Stream, CutOffPercentage, EligibilityCriteria)
VALUES
    (@CollegeID, N'B.Sc. Example Subject', N'Science', 75.00,
     N'10+2 with the required science subjects; verify the official notice.');

SET @CourseID = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.CareerPaths (CourseID, Industries, GovExams, HigherStudies)
VALUES
    (@CourseID, N'Research, education, industry',
     N'WBCS, SSC, relevant subject examinations',
     N'M.Sc. in the subject or a related field');
GO
```

The sample cut-offs in the database are indicative only. Keep the eligibility and cut-off content current and accurate for each admission year. The careers page displays the college associated with each course, so course rows should refer to the correct `CollegeID`.

## 9. Adding a notification or deadline

Add a row in SSMS. Use `All` to show it to every student; otherwise use the current-class value such as `Class 12` or `Graduates`.

```sql
USE DigitalGuidanceDB;
GO

INSERT dbo.Notifications (Title, Description, DeadlineDate, TargetAudience)
VALUES
    (N'Example scholarship deadline',
     N'Check the official scholarship portal for eligibility and documents.',
     '2026-12-15',
     N'All');
GO
```

The sample dates in `schema.sql` are created relative to the day that script runs. For real updates, insert the official date as a SQL `date` value. Past deadlines are hidden by the current queries.

## 10. Adding quiz questions or options

Add a question to `Questions`, then add its answer choices to `Options`. Every choice should map to one currently supported stream. `Score` must be greater than zero.

```sql
USE DigitalGuidanceDB;
GO

DECLARE @QuestionID INT;

INSERT dbo.Questions (QuestionText)
VALUES (N'Which activity would you most like to try?');

SET @QuestionID = CONVERT(INT, SCOPE_IDENTITY());

INSERT dbo.Options (QuestionID, OptionText, StreamName, Score)
VALUES
    (@QuestionID, N'Write or discuss an idea', N'Arts', 2),
    (@QuestionID, N'Test or investigate a question', N'Science', 2),
    (@QuestionID, N'Plan a business or budget', N'Commerce', 2),
    (@QuestionID, N'Build or repair something', N'Vocational', 2);
GO
```

The current quiz submission logic requires exactly **10 answers**, one for each question, and the result bar chart is sized for scores up to 20. The seeded quiz has 10 questions with a score of 2 per answer.

- When replacing a question while keeping 10 total questions and the same scoring, the data-only workflow above is sufficient.
- When adding or removing questions, update the 10-answer validation in `Services/QuizService.cs` and the maximum-score calculation in `Views/Quiz/Result.cshtml`.
- Review seed question identifiers before relying on them. The current seed inserts options against the question IDs produced by a fresh database's identity sequence.

## 11. Adding a new stream

Adding another course row with an existing stream is database-only. Adding a **new quiz stream** is not database-only: the current scoring design has four named result columns and the UI/controller logic explicitly uses those four names.

To introduce a new quiz stream correctly:

1. Decide the stream name and use it consistently in the database, C# code, and views.
2. Update the `Options.StreamName` `CHECK` constraint in `Database/schema.sql` to allow the additional name. For an already-created database, drop and recreate its constraint with a migration/change script appropriate to that database.
3. Decide how its score will be stored. The current `QuizResults` table contains fixed columns (`ArtsScore`, `ScienceScore`, `CommerceScore`, `VocationalScore`); add a score column for the new stream or redesign result storage before recording it.
4. Update `Models/PlatformModels.cs` to represent the extra score.
5. Update scoring and recommendation logic in `Services/QuizService.cs`.
6. Update the result bars in `Views/Quiz/Result.cshtml` and the quiz result display as needed.
7. Add the new stream to filter choices in `Views/Careers/Index.cshtml` and `Views/Colleges/Index.cshtml`.
8. Add balanced options for the new stream to the questions in SSMS and verify the updated quiz with an account.
9. Build and test quiz submission, score totals, recommendations, course filtering, college filtering, and dashboard matching.

The `Courses.Stream` column is currently free text, so its existing table does not enforce a stream list. However, the quiz option stream constraint and result-score shape do enforce the four-stream design. Do not add an option with an unsupported name expecting the current result service to display and persist a score for it.

## 12. Security and operational notes

- SQL values are sent through `SqlParameter` instances in the data services. Do not build SQL by concatenating user-provided text.
- Registration stores a PBKDF2 password hash with a random salt, not the submitted password.
- MVC POST forms use anti-forgery protection.
- Quiz and dashboard routes require a signed-in student. Logout is also a POST form.
- Do not publish real database credentials in a source repository. For deployment, provide secrets through a protected configuration source or environment variables and configure a production SQL connection securely.
- The local connection string uses Windows Integrated Security. The operating-system identity running the web process needs SQL Server permissions.
- Keep the schema/seed script for first-time setup separate from day-to-day data entry. Use targeted `INSERT`/`UPDATE` statements in SSMS for ongoing changes.
- Back up the database before changing production college, course, or deadline data.

## 13. Main routes

| Page | Route |
|---|---|
| Landing page | `/` |
| Register | `/Account/Register` |
| Sign in | `/Account/Login` |
| Profile | `/Account/Profile` (sign-in required) |
| Dashboard | `/Dashboard` (sign-in required) |
| Aptitude quiz | `/Quiz` (sign-in required) |
| Course and career directory | `/Careers` |
| College directory | `/Colleges` |
| Important dates | `/Notifications` |
