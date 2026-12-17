using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HIKToday.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HIKToday.Web.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ISignupNotificationService _signupNotifier;

    public RegisterModel(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        ISignupNotificationService signupNotifier)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _signupNotifier = signupNotifier;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "That email does not look right.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Please choose a password.")]
        [StringLength(100, ErrorMessage = "Use at least {2} characters.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The two passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";

        [StringLength(40)]
        [Display(Name = "Player name (optional)")]
        public string? PlayerName { get; set; }

        [StringLength(6)]
        [Display(Name = "Jersey # (optional)")]
        public string? JerseyNumber { get; set; }
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        returnUrl ??= Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
        var result = await _userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            var isFirstAdmin = (await _userManager.GetUsersInRoleAsync("Admin")).Count == 0;
            string[] rolesToAssign = isFirstAdmin ? ["Admin", "Coach", "Parent"] : ["Parent"];
            foreach (var role in rolesToAssign)
            {
                if (await _roleManager.RoleExistsAsync(role))
                {
                    await _userManager.AddToRoleAsync(user, role);
                }
            }

            var playerName = Input.PlayerName?.Trim();
            var jerseyNumber = Input.JerseyNumber?.Trim().TrimStart('#');
            if (!string.IsNullOrWhiteSpace(playerName))
            {
                await _userManager.AddClaimAsync(user, new Claim(PlayerProfileHelper.PlayerNameClaim, playerName));
            }
            if (!string.IsNullOrWhiteSpace(jerseyNumber))
            {
                await _userManager.AddClaimAsync(user, new Claim(PlayerProfileHelper.JerseyNumberClaim, jerseyNumber));
            }

            var displayEmail = user.Email ?? user.UserName ?? "New member";
            var playerTag = PlayerProfileHelper.FormatDisplayName(playerName, jerseyNumber, "");
            var notifyLabel = string.IsNullOrWhiteSpace(playerTag) ? displayEmail : $"{displayEmail} ({playerTag})";
            await _signupNotifier.NotifyNewSignupAsync(notifyLabel, rolesToAssign);
            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return Page();
    }
}
