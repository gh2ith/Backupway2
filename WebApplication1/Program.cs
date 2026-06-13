// ============================================================
// Program.cs — THE STARTING POINT OF THE ENTIRE APPLICATION
// ============================================================
// Think of this file like turning the key in a car's ignition.
// It sets up everything the app needs BEFORE any user visits the website.
// This file runs ONCE when the server starts.
// ============================================================

// These "using" lines are like importing tools from a toolbox.
// We need them to use features like authentication and database access.
using Microsoft.AspNetCore.Authentication.Cookies;  // Lets us use cookie-based login
using Microsoft.EntityFrameworkCore;                 // Lets us talk to the MySQL database
using WebApplication1.Data;                          // Our own database context (MydbContext)

// ==================== STEP 1: BUILD THE APP ====================
// Create the application builder — this is where we register all "services"
// (services = things the app needs, like database access, login system, etc.)
var builder = WebApplication.CreateBuilder(args);

// ---------- DATABASE CONNECTION ----------
// Read the database connection string from appsettings.json
// This tells the app WHERE the MySQL database is (server, port, username, password)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Register the database context as a service.
// Now ANY page can ask for MydbContext and the framework will give it one automatically.
// This is called "Dependency Injection" — instead of creating database connections manually,
// the framework creates them for us and passes them where needed.
builder.Services.AddDbContext<MydbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36))));

// ---------- AUTHENTICATION (LOGIN SYSTEM) ----------
// Set up cookie-based authentication.
// When a user logs in, the server creates a small "cookie" (a tiny file)
// and sends it to the user's browser. On every future request, the browser
// sends that cookie back, so the server knows who they are.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";       // Where to redirect if not logged in
        options.LogoutPath = "/Account/Logout";     // Where to go when logging out
        options.AccessDeniedPath = "/Account/Login"; // Where to go if access is denied
    });

// ---------- RAZOR PAGES ----------
// Register Razor Pages as the UI framework.
// Razor Pages = each page is a .cshtml file (HTML + C#) paired with a .cshtml.cs file (C# logic)
builder.Services.AddRazorPages();

// ==================== STEP 2: CONFIGURE THE APP ====================
// Now that all services are registered, build the actual app.
var app = builder.Build();

// ---------- ERROR HANDLING ----------
// In production (not development), show a friendly error page instead of crash details
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // Tells browsers to always use HTTPS
}

// ---------- MIDDLEWARE PIPELINE ----------
// Middleware = things that happen to EVERY request, in order, like a chain.
// Each line below adds one "link" to that chain.

app.UseHttpsRedirection();  // Force HTTPS (secure connection)
app.UseStaticFiles();       // Serve files from wwwroot/ (CSS, images, etc.)

app.UseRouting();           // Figure out which page the URL maps to

app.UseAuthentication();    // Check: "Is this user logged in?" (reads the cookie)
app.UseAuthorization();     // Check: "Is this user ALLOWED to see this page?"

app.MapRazorPages();        // Connect URLs to Razor Pages (e.g., /Account/Login → Pages/Account/Login.cshtml)

// ==================== STEP 3: SEED THE DATABASE ====================
// On first run, create the database tables and insert default data
// (admin account, sample student, sample company, etc.)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<MydbContext>();
        context.Database.EnsureCreated();                    // Create tables if they don't exist
        await DbSeeder.SeedDefaultDataAsync(context);        // Insert default users/data
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred setting up the database.");
    }
}

// ==================== STEP 4: START LISTENING ====================
// Start the web server. From this point on, the app is live and waiting for visitors.
app.Run();
