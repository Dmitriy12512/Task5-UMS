using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Models;
using UMS.Services;
using UMS.ViewModels;

namespace UMS.Controllers;

[Authorize]
public class UserController(UserService userService) : Controller
{
    private readonly UserService _userService = userService;

    [HttpGet]
    public async Task<IActionResult> UMS (string? sort, string? sortDir, string? filter, CancellationToken cancellationToken)
    {
        var aSort = string.IsNullOrWhiteSpace(sort) ? "lastlogin" : sort.ToLowerInvariant();
        var aSortDir = string.Equals(sortDir, "asc") ? "asc" : "desc";
        var users = await _userService.GetUsersAsync(aSort, aSortDir, filter, cancellationToken);

        var vm = new UsersTableViewModel
        {
            Users = users,
            Sort = aSort,
            SortDir = aSortDir,
            Filter = filter
        };
        
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Block (int[] uIds, CancellationToken cancellationToken)
    {
        if (uIds.Length == 0)
        {
            TempData["Info"] = "Select at least one user to block";
            return RedirectToAction(nameof(UMS));
        }

        var count = await _userService.BlockUserAsync(uIds, cancellationToken);
        TempData["Success"] = count > 1 ? $"Blocked {count} users." : $"Blocked {count} user.";
        return RedirectToAction(nameof(UMS));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unblock (int[] uIds, CancellationToken cancellationToken)
    {
        if (uIds.Length == 0)
        {
            TempData["Info"] = "Select at least one user to unblock";
            return RedirectToAction(nameof(UMS));
        }

        var count = await _userService.UnblockUserAsync(uIds, cancellationToken);
        TempData["Success"] = count > 1 ? $"Unblocked {count} users." : $"Unblocked {count} user.";
        return RedirectToAction(nameof(UMS));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int[] uIds, CancellationToken cancellationToken)
    {
        if (uIds.Length == 0)
        {
            TempData["Info"] = "Select at least one user to delete.";
            return RedirectToAction(nameof(UMS));
        }

        var count = await _userService.DeleteUsers(uIds, cancellationToken);
        TempData["Success"] = count > 1 ? $"Deleted {count} users." : $"Deleted {count} user.";
        return RedirectToAction(nameof(UMS));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUnverified(CancellationToken cancellationToken)
    {
        var count = await _userService.DeleteUnverified(cancellationToken);
        TempData["Success"] = count > 0 ? count > 1 ? $"Deleted {count} users." : $"Deleted {count} user." : "No unverified users found.";
        return RedirectToAction(nameof(UMS));
    }
}