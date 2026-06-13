// ============================================================
// User.cs — THE LOGIN ACCOUNT MODEL
// ============================================================
// This represents the "user" table in the database.
// Every person who can log in has a row in this table.
// It stores their email, password (hashed), and role.
//
// ROLES: "Admin", "Student", "Company", "Supervisor"
//
// The UserId is shared with the profile tables:
//   - If Role = "Student",    then UserId matches StudentId in the student table
//   - If Role = "Company",    then UserId matches CompanyId in the company table
//   - If Role = "Supervisor", then UserId matches SupervisorId in the supervisor table
// ============================================================

namespace WebApplication1.Models;

public partial class User
{
    // Primary Key — unique ID for each user
    public int UserId { get; set; }

    // Foreign Key — which college this user belongs to (nullable)
    public int? CollegeId { get; set; }

    // The user's email — used as their login username
    public string? Email { get; set; }

    // The user's password — stored as a SHA-256 hash (not plain text!)
    public string? Password { get; set; }

    // The user's role — determines what pages they can access
    // Values: "Admin", "Student", "Company", "Supervisor"
    public string? Role { get; set; }

    // Navigation property — lets us access the College object directly
    // Example: user.College.CollegeName instead of querying separately
    public virtual College? College { get; set; }
}
