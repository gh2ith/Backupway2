// ============================================================
// Settings.cshtml.cs — THE SETTINGS PAGE LOGIC (Change Password)
// ============================================================
// This page lets any logged-in user change their password.
//
// HOW IT WORKS:
// 1. OnGetAsync() → Load the page, show the user's email and role
// 2. User fills in: current password, new password, confirm new password
// 3. OnPostAsync() → Validate everything, then update the password in the database
//
// [Authorize] = only logged-in users can access this page.
// If someone who is NOT logged in tries to visit /Account/Settings,
// they get automatically redirected to /Account/Login.
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Pages.Account
{
    [Authorize]  // ← This attribute blocks non-logged-in users
    public class SettingsModel : PageModel
    {
        private readonly MydbContext _context;

        public SettingsModel(MydbContext context)
        {
            _context = context;
        }

        // These are displayed on the page (read-only)
        public string UserEmail { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;

        // [BindProperty] = this gets filled with the form data when submitted
        [BindProperty]
        public PasswordInput PasswordForm { get; set; } = default!;

        // [TempData] = messages that survive ONE redirect, then disappear
        // Used to show "Password updated successfully!" after the page refreshes
        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        // This inner class defines what the password form collects
        public class PasswordInput
        {
            public string CurrentPassword { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        // ==================== GET REQUEST ====================
        // Runs when someone visits /Account/Settings
        public async Task<IActionResult> OnGetAsync()
        {
            // Get the logged-in user's email from their cookie claims
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return RedirectToPage("/Account/Login");

            // Look up the user in the database
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return RedirectToPage("/Account/Login");

            // Set the display values
            UserEmail = user.Email ?? string.Empty;
            UserRole = user.Role ?? string.Empty;

            return Page();
        }

        // ==================== POST REQUEST ====================
        // Runs when the user submits the "Change Password" form
        public async Task<IActionResult> OnPostAsync()
        {
            // Re-fetch the user (we need fresh data from the database)
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return RedirectToPage("/Account/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return RedirectToPage("/Account/Login");

            UserEmail = user.Email ?? string.Empty;
            UserRole = user.Role ?? string.Empty;

            // VALIDATION 1: Is the current password correct?
            if (!DbSeeder.VerifyPassword(PasswordForm.CurrentPassword, user.Password ?? ""))
            {
                ErrorMessage = "Current password is incorrect.";
                return Page();
            }

            // VALIDATION 2: Is the new password long enough?
            if (string.IsNullOrWhiteSpace(PasswordForm.NewPassword) || PasswordForm.NewPassword.Length < 6)
            {
                ErrorMessage = "New password must be at least 6 characters.";
                return Page();
            }

            // VALIDATION 3: Do the new password and confirmation match?
            if (PasswordForm.NewPassword != PasswordForm.ConfirmPassword)
            {
                ErrorMessage = "New password and confirmation do not match.";
                return Page();
            }

            // ALL CHECKS PASSED — update the password
            user.Password = DbSeeder.HashPassword(PasswordForm.NewPassword);
            await _context.SaveChangesAsync();  // Save to database

            SuccessMessage = "Password updated successfully!";
            return RedirectToPage();  // Refresh the page (shows the success message)
        }
    }
}
