using System.Security.Claims;
using DigitalGuidance.Models;
using DigitalGuidance.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

[Authorize]
public sealed class QuizController(QuizService quizzes, ILogger<QuizController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new QuizAnswerViewModel { Questions = quizzes.GetQuestions() });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Submit(List<int> selectedOptionIds)
    {
        try
        {
            var result = quizzes.SaveResult(
                int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), selectedOptionIds);
            return View("Result", new QuizResultViewModel { Result = result });
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception, "Invalid quiz answers submitted by user.");
            TempData["Error"] = exception.Message;
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not save quiz result.");
            TempData["Error"] = "We could not save your result. Please try again.";
            return RedirectToAction(nameof(Index));
        }
    }
}
