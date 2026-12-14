using DigitalGuidance.Services;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

public sealed class CollegesController(CollegeService colleges) : Controller
{
    public IActionResult Index(string? location, string? stream, string? courseName, bool nearMe = false,
        double? latitude = null, double? longitude = null)
    {
        var results = colleges.Search(location, stream, courseName);
        if (nearMe && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180)
            CollegeService.SortByDistance(results, latitude.Value, longitude.Value);
        ViewBag.Location = location;
        ViewBag.Stream = stream;
        ViewBag.CourseName = courseName;
        ViewBag.NearMe = nearMe;
        return View(results);
    }
}
