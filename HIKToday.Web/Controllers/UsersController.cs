using HIKToday.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HIKToday.Web.Controllers;

/// <summary>
/// Manages registered users, roles, and role assignments using Identity managers.
/// </summary>
[Authorize]
public class UsersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;

    public UsersController(
        ApplicationDbContext context,
        RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.OrderBy(u => u.Email).ToListAsync();
        var userRoles = new Dictionary<string, IList<string>>();
        foreach (var user in users)
        {
            userRoles[user.Id] = await _userManager.GetRolesAsync(user);
        }

        var admins = await _userManager.GetUsersInRoleAsync("Admin");
        ViewBag.UserRoles = userRoles;
        ViewBag.NeedsAdminBootstrap = admins.Count == 0;
        ViewBag.CanManageRoles = await CanManageRolesAsync();
        return View(users);
    }

    public async Task<IActionResult> AddNewRole()
    {
        if (!await CanManageRolesAsync())
        {
            return Forbid();
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNewRole(string roleName)
    {
        if (!await CanManageRolesAsync())
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(roleName))
        {
            TempData["Message"] = "Please enter a role name.";
            return View();
        }

        var trimmed = roleName.Trim();
        var result = await _roleManager.CreateAsync(new IdentityRole(trimmed));
        if (!result.Succeeded)
        {
            TempData["Message"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return View();
        }

        TempData["Message"] = $"Created role {trimmed}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> AssignRole()
    {
        if (!await CanManageRolesAsync())
        {
            return Forbid();
        }

        ViewBag.Users = await _context.Users.OrderBy(u => u.Email).ToListAsync();
        ViewBag.Roles = await _context.Roles.OrderBy(r => r.Name).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(string userId, string roleName)
    {
        if (!await CanManageRolesAsync())
        {
            return Forbid();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(roleName))
        {
            TempData["Message"] = "Select a valid user and role.";
            return RedirectToAction(nameof(AssignRole));
        }

        var result = await _userManager.AddToRoleAsync(user, roleName);
        if (!result.Succeeded)
        {
            TempData["Message"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = $"Assigned {roleName} to {user.Email}. Log out and back in for role changes to take effect.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string userId, string roleName)
    {
        if (!await CanManageRolesAsync())
        {
            return Forbid();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(roleName))
        {
            TempData["Message"] = "Select a valid user and role.";
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1 && admins.Any(a => a.Id == user.Id))
            {
                TempData["Message"] = "You cannot remove the last Admin account.";
                return RedirectToAction(nameof(Index));
            }
        }

        var result = await _userManager.RemoveFromRoleAsync(user, roleName);
        if (!result.Succeeded)
        {
            TempData["Message"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = $"Removed {roleName} from {user.Email}. Log out and back in for role changes to take effect.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CanManageRolesAsync()
    {
        return User.IsInRole("Admin") || (await _userManager.GetUsersInRoleAsync("Admin")).Count == 0;
    }
}
