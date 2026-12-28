using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Services;
using UMS.ViewModels;

namespace UMS.Controllers;

[AllowAnonymous]
public class AccountController (UserService userService, EmailQueue emailQueue) : Controller
{
    private readonly UserService _userService = userService;
    private readonly EmailQueue _emailQueue = emailQueue;

    [HttpGet]
    [Route("/Login", Name = "login")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true) 
            return RedirectToRoute("home");
        
        return View();
    }
    
    [HttpPost]
    [Route("/Login", Name = "login-post")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) 
            return View(model);
        
        var user = await _userService.LoginAsync(model, cancellationToken);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password, or account is blocked.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties
        );

        return RedirectToRoute("home");
    }

    [HttpGet]
    [Route("/Register", Name = "register")]
    public IActionResult Registration ()
    {
        if (User.Identity?.IsAuthenticated == true) 
            return RedirectToRoute("home");
         
        return View();
    }

    [HttpPost]
    [Route("/Register", Name = "register-post")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registration (RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) 
            return View(model);

        var verificationToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        var registration = await _userService.RegisterAsync(model, verificationToken, cancellationToken);
        if (!registration)
        {
            ModelState.AddModelError(string.Empty, "An account with this email is already exists.");
            return View(model);
        }

        var verifyUrl = Url.Link("verify-email", new { token = verificationToken });

        if (string.IsNullOrWhiteSpace(verifyUrl)) 
            throw new InvalidOperationException("Could not generate the email verification URL.");
        

        _emailQueue.Enqueue(new EmailJob(
            model.Email.Trim().ToLowerInvariant(),
            model.Name.Trim(),
            verifyUrl));

        TempData["Success"] = "Registration successful! You can now sign in to the system. Email has been sent to Mailtrap";
        return RedirectToRoute("login");
    }

    [HttpGet]
    [AllowAnonymous]
    [Route("/VerifyEmail", Name = "verify-email")]
    public async Task<IActionResult> VerifyEmail(string token, CancellationToken cancellationToken)
    {

        var verified = await _userService.VerifyEmailAsync(token, cancellationToken);

        if (!verified)
        {
            TempData["Error"] = "The verification link is invalid or has already been used or you have been blocked.";
            return RedirectToRoute("login");
        }

        TempData["Success"] = "Email verified successfully.";
        return RedirectToRoute("login");
    }

    [HttpPost]
    [Route("/Logout", Name = "logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToRoute("login");
    }
}