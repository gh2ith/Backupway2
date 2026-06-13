// ============================================================
// Logout.cshtml.cs — THE LOGOUT PAGE LOGIC
// ============================================================
// Super simple: when the user clicks "Logout", this deletes their
// authentication cookie, so they're no longer logged in.
// Then it sends them back to the login page.
// ============================================================

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages.Account
{
    public class LogoutModel : PageModel
    {
        // Runs when the logout form is submitted (POST request)
        // We use POST instead of GET for security — you can't accidentally
        // log someone out by tricking them into clicking a link.
        public async Task<IActionResult> OnPostAsync()
        {
            // Delete the authentication cookie from the browser
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Send the user back to the login page
            return RedirectToPage("/Account/Login");
        }
    }
}
