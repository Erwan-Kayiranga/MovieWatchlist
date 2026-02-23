using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieWatchlist.Data.Models;

namespace MovieWatchlist.Pages.Admin.Users
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public EditModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public ApplicationUser TargetUser { get; set; } = default!;
        public IList<string> CurrentRoles { get; set; } = new List<string>();

        [BindProperty]
        public string Id { get; set; } = "";

        [BindProperty]
        public bool MakeAdmin { get; set; }

        [BindProperty]
        public bool LockAccount { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            TargetUser = user;
            Id = user.Id;

            CurrentRoles = await _userManager.GetRolesAsync(user);
            MakeAdmin = CurrentRoles.Contains("Admin");

            LockAccount = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null) return NotFound();

            // Roles: Admin on/off
            var roles = await _userManager.GetRolesAsync(user);

            if (MakeAdmin && !roles.Contains("Admin"))
                await _userManager.AddToRoleAsync(user, "Admin");

            if (!MakeAdmin && roles.Contains("Admin"))
                await _userManager.RemoveFromRoleAsync(user, "Admin");

            // Lock / Unlock
            await _userManager.SetLockoutEnabledAsync(user, true);

            if (LockAccount)
            {
                // lock for 30 days (can change)
                user.LockoutEnd = DateTimeOffset.UtcNow.AddDays(30);
            }
            else
            {
                user.LockoutEnd = null;
            }

            await _userManager.UpdateAsync(user);

            return RedirectToPage("./Edit", new { id = user.Id });
        }

        public async Task<IActionResult> OnPostUnlockNowAsync()
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null) return NotFound();

            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);

            return RedirectToPage("./Edit", new { id = user.Id });
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user == null) return NotFound();

            // Prevent deleting yourself by mistake (optional but smart)
            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId == user.Id)
            {
                ModelState.AddModelError("", "You cannot delete your own admin account while logged in.");
                TargetUser = user;
                CurrentRoles = await _userManager.GetRolesAsync(user);
                return Page();
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Failed to delete user.");
                TargetUser = user;
                CurrentRoles = await _userManager.GetRolesAsync(user);
                return Page();
            }

            return RedirectToPage("./Index");
        }

public string? GeneratedResetLink { get; set; }

public async Task<IActionResult> OnPostForceResetAsync()
{
    var user = await _userManager.FindByIdAsync(Id);
    if (user == null) return NotFound();

    user.MustChangePassword = true;

    // optional but recommended: invalidate existing sessions
    await _userManager.UpdateSecurityStampAsync(user);

    await _userManager.UpdateAsync(user);

    TempData["StatusMessage"] = "User will be forced to change password on next login.";

    return RedirectToPage();
}

    }
}