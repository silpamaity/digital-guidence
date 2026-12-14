using DigitalGuidance.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

public sealed class NotificationsController(NotificationService notifications) : Controller
{
    public IActionResult Index() => View(notifications.GetUpcoming());
}
