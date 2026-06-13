// ============================================================
// Login.cshtml.cs — THE LOGIN PAGE LOGIC
// ============================================================
// This is the "brain" behind the login page (Login.cshtml is the "face").
// 
// HOW LOGIN WORKS:
// 1. User visits /Account/Login → OnGet() runs → shows the login form
// 2. User types email + password and clicks "Sign In"
// 3. The form sends a POST request → OnPostAsync() runs
// 4. We look up the email in the database
// 5. We hash the typed password and compare it to the stored hash
// 6. If it matches → create a cookie and redirect to their dashboard
// 7. If it doesn't match → show "Invalid login attempt"
// ============================================================

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Pages.Account
{
    public class LoginModel : PageModel
    {
        // The database context — injected automatically by the framework
        private readonly MydbContext _context;

        // Constructor — the framework creates a MydbContext and passes it here
        public LoginModel(MydbContext context)
        {
            _context = context;
        }

        // [BindProperty] = automatically filled with form data when the user submits
        [BindProperty]
        public InputModel Input { get; set; } = default!;

        // Where to redirect after login (optional)
        public string? ReturnUrl { get; set; }

        // Temporary message shown on error (survives one redirect)
        [TempData]
        public string? ErrorMessage { get; set; }

        // This inner class defines what the login form collects
        public class InputModel
        {
            public required string Email { get; set; }
            public required string Password { get; set; }
        }

        // ==================== GET REQUEST ====================
        // Runs when someone visits /Account/Login (just opens the page)
        public IActionResult OnGet(string? returnUrl = null)
        {
            // If user is ALREADY logged in, skip the login page
            // and send them straight to their dashboard
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                if (role == "Admin") return RedirectToPage("/Admin/Index");
                if (role == "Supervisor") return RedirectToPage("/Supervisor/Dashboard");
                if (role == "Company") return RedirectToPage("/Company/Dashboard");
                if (role == "Student") return RedirectToPage("/Student/Dashboard");
                return RedirectToPage("/Index");
            }

            // Show any error message from a previous failed attempt
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            ReturnUrl = returnUrl ?? Url.Content("~/");
            return Page();
        }

        // ==================== POST REQUEST ====================
        // Runs when the user clicks "Sign In" (submits the form)
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                // Step 1: Find the user by email in the database
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == Input.Email);

                // Step 2: Verify the password
                // DbSeeder.VerifyPassword hashes the input and compares to stored hash
                if (user != null && DbSeeder.VerifyPassword(Input.Password, user.Password ?? ""))
                {
                    // Step 3: Create "claims" — pieces of info stored in the cookie
                    // These are like an ID card the user carries around
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name, user.Email ?? string.Empty));   // Display name
                    claims.Add(new Claim(ClaimTypes.Email, user.Email ?? string.Empty));  // Email
                    claims.Add(new Claim(ClaimTypes.Role, user.Role ?? string.Empty));    // Role (Admin/Student/etc.)
                    claims.Add(new Claim("UserId", user.UserId.ToString()));              // User ID number

                    // Step 4: Create an identity from the claims and sign in
                    // This creates the authentication cookie in the browser
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal);

                    // Step 5: Redirect to the correct dashboard based on role
                    var role = user.Role ?? "";
                    if (role == "Admin") return RedirectToPage("/Admin/Index");
                    if (role == "Supervisor") return RedirectToPage("/Supervisor/Dashboard");
                    if (role == "Company") return RedirectToPage("/Company/Dashboard");
                    if (role == "Student") return RedirectToPage("/Student/Dashboard");

                    return LocalRedirect(returnUrl);
                }

                // If we get here, email or password was wrong
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            // If form validation failed (e.g., empty fields)
            return Page();
        }
    }
}
