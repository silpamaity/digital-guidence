using System.Security.Claims;
using DigitalGuidance.Models;
using DigitalGuidance.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalGuidance.Controllers;

public sealed class AccountController(UserService users, ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            if (users.EmailExists(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
                return View(model);
            }
            var id = users.Create(new User
            {
                Name = model.Name.Trim(), Email = model.Email.Trim(),
                PasswordHash = PasswordHasher.Hash(model.Password)
            });
            return await SignInUser(id, model.Name, model.Email);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to register an account.");
            ModelState.AddModelError("", "We could not create your account right now. Please try again.");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var user = users.GetByEmail(model.Email.Trim());
            if (user is null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Email or password is incorrect.");
                return View(model);
            }
            return await SignInUser(user.UserID, user.Name, user.Email);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to sign in.");
            ModelState.AddModelError("", "Sign in is temporarily unavailable. Please try again.");
            return View(model);
        }
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public IActionResult Profile()
    {
        var user = users.GetById(CurrentUserId());
        return user is null ? NotFound() : View(user);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult Profile(User model)
    {
        model.UserID = CurrentUserId();
        ModelState.Remove(nameof(model.Name));
        ModelState.Remove(nameof(model.Email));
        ModelState.Remove(nameof(model.PasswordHash));
        ModelState.Remove(nameof(model.Age));
        if (!ModelState.IsValid) return View(users.GetById(model.UserID));
        try
        {
            users.UpdateProfile(model);
            TempData["Success"] = "Your profile has been updated.";
            return RedirectToAction(nameof(Profile));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unable to update profile for user {UserId}.", model.UserID);
            ModelState.AddModelError("", "We could not save your profile. Please try again.");
            return View(users.GetById(model.UserID));
        }
    }

    private async Task<IActionResult> SignInUser(int id, string name, string email)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email)
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14) });
        return RedirectToAction("Index", "Dashboard");
    }

    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
