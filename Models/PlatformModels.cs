using System.ComponentModel.DataAnnotations;

namespace DigitalGuidance.Models;

public sealed class User
{
    public int UserID { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    [Range(13, 100)]
    public int? Age { get; set; }
    public string? Gender { get; set; }
    public string? CurrentClass { get; set; }
    public string? PreferredStream { get; set; }
    public string? AcademicInterests { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class Question
{
    public int QuestionID { get; set; }
    public string QuestionText { get; set; } = "";
    public List<QuizOption> Options { get; set; } = [];
}

public sealed class QuizOption
{
    public int OptionID { get; set; }
    public int QuestionID { get; set; }
    public string OptionText { get; set; } = "";
    public string StreamName { get; set; } = "";
    public int Score { get; set; }
}

public sealed class QuizResult
{
    public int ResultID { get; set; }
    public int UserID { get; set; }
    public int ArtsScore { get; set; }
    public int ScienceScore { get; set; }
    public int CommerceScore { get; set; }
    public int VocationalScore { get; set; }
    public string RecommendedStream { get; set; } = "";
    public DateTime TakenOn { get; set; }
}

public sealed class College
{
    public int CollegeID { get; set; }
    public string Name { get; set; } = "";
    public string Location { get; set; } = "";
    public string Facilities { get; set; } = "";
    public bool IsGovernment { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public List<Course> Courses { get; set; } = [];
    public double? DistanceKm { get; set; }
}

public sealed class Course
{
    public int CourseID { get; set; }
    public int CollegeID { get; set; }
    public string CollegeName { get; set; } = "";
    public string CourseName { get; set; } = "";
    public string Stream { get; set; } = "";
    public decimal CutOffPercentage { get; set; }
    public string EligibilityCriteria { get; set; } = "";
    public string Industries { get; set; } = "";
    public string GovExams { get; set; } = "";
    public string HigherStudies { get; set; } = "";
}

public sealed class CareerPath
{
    public int PathID { get; set; }
    public int CourseID { get; set; }
    public string Industries { get; set; } = "";
    public string GovExams { get; set; } = "";
    public string HigherStudies { get; set; } = "";
}

public sealed class Notification
{
    public int NotificationID { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime DeadlineDate { get; set; }
    public string TargetAudience { get; set; } = "";
    public int DaysLeft => Math.Max(0, (DeadlineDate.Date - DateTime.Today).Days);
}

public sealed class RegisterViewModel
{
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)]
    public string Password { get; set; } = "";
    [Compare(nameof(Password)), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public sealed class QuizAnswerViewModel
{
    public List<Question> Questions { get; set; } = [];
    public List<int> SelectedOptionIds { get; set; } = [];
}

public sealed class QuizResultViewModel
{
    public QuizResult Result { get; set; } = new();
}

public sealed class DashboardViewModel
{
    public User Student { get; set; } = new();
    public QuizResult? LatestResult { get; set; }
    public List<Course> MatchingCourses { get; set; } = [];
    public List<College> MatchingColleges { get; set; } = [];
    public List<Notification> UpcomingNotifications { get; set; } = [];
}
