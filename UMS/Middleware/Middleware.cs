using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.Models;

namespace UMS.Middleware;

public class Middleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    private static readonly string[] ExcludedPrefixes =
    [
        "/Account/Login",
        "/Account/Register",
        "/Account/Logout",
        "/Account/VerifyEmail",
        "/css",
        "/js",
        "/lib",
        "/favicon.ico"
    ];

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        if (context.User.Identity?.IsAuthenticated != true || ShouldSkip(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var idClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
        {
            await SignOutAndRedirectAsync(context);
            return;
        }

        var status = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => (Status?)u.Status)
            .FirstOrDefaultAsync(context.RequestAborted);

        if (status is null || status == Status.Blocked)
        {
            await SignOutAndRedirectAsync(context);
            return;
        }

        await _next(context);
    }

    private static bool ShouldSkip(PathString path)
    {
        foreach (var prefix in ExcludedPrefixes)
        {
            if (path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private static async Task SignOutAndRedirectAsync(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.Response.Redirect("/Account/Login");
    }
}