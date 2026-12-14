using DigitalGuidance.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

public sealed class CareersController(CareerService careers) : Controller
{
    public IActionResult Index(string? search, string? stream)
    {
        ViewBag.Search = search;
        ViewBag.Stream = stream;
        return View(careers.GetCourses(search, stream));
    }
}
