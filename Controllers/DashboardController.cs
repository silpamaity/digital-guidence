using System.Security.Claims;
using DigitalGuidance.Models;
using DigitalGuidance.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

[Authorize]
public sealed class DashboardController(
    UserService users, QuizService quizzes, CollegeService colleges,
    CareerService careers, NotificationService notifications,
    ILogger<DashboardController> logger) : Controller
{
    public IActionResult Index()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var student = users.GetById(userId);
            if (student is null) return NotFound();
            var stream = student.PreferredStream;
            return View(new DashboardViewModel
            {
                Student = student,
                LatestResult = quizzes.GetLatestResult(userId),
                MatchingCourses = careers.GetCourses(null, stream).Take(4).ToList(),
                MatchingColleges = colleges.Matching(stream),
                UpcomingNotifications = notifications.GetUpcoming(student.CurrentClass).Take(5).ToList()
            });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to load the student dashboard.");
            TempData["Error"] = "The dashboard could not be loaded. Please try again.";
            return RedirectToAction("Index", "Home");
        }
    }
}
