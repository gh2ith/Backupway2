// ============================================================
// DbSeeder.cs — DATABASE SEED DATA
// ============================================================
// This class inserts default/sample data into the database
// when the app starts for the first time (empty database).
//
// It creates:
//   1 College (College of IT)
//   4 Users  (1 Admin, 1 Supervisor, 1 Company, 1 Student)
//   1 Supervisor profile
//   1 Company profile
//   1 Student profile
//
// DEFAULT LOGIN CREDENTIALS (all use the same password):
//   Admin:      admin@uni.edu       / Password123!
//   Supervisor: dr.smith@uni.edu    / Password123!
//   Company:    hr@techcorp.com     / Password123!
//   Student:    student1@uni.edu    / Password123!
//
// It also has helper methods for password hashing and verification.
// ============================================================

using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class DbSeeder
    {
        // This method runs on app startup (called from Program.cs)
        // It checks if each table is empty, and if so, inserts default data
        public static async Task SeedDefaultDataAsync(MydbContext context)
        {
            // ---- Seed College ----
            // Only insert if the college table is empty
            if (!context.Colleges.Any())
            {
                context.Colleges.Add(new College
                {
                    CollegeId = 1,
                    CollegeName = "College of IT",
                    UniName = "Jordan University"
                });
                await context.SaveChangesAsync();
            }

            // ---- Seed Users (Login Accounts) ----
            // Each user gets a unique ID that matches their profile table ID
            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User { UserId = 1, CollegeId = 1, Email = "admin@uni.edu", Password = HashPassword("Password123!"), Role = "Admin" },
                    new User { UserId = 2, CollegeId = 1, Email = "dr.smith@uni.edu", Password = HashPassword("Password123!"), Role = "Supervisor" },
                    new User { UserId = 3, CollegeId = 1, Email = "hr@techcorp.com", Password = HashPassword("Password123!"), Role = "Company" },
                    new User { UserId = 4, CollegeId = 1, Email = "student1@uni.edu", Password = HashPassword("Password123!"), Role = "Student" }
                };
                context.Users.AddRange(users);
                await context.SaveChangesAsync();
            }

            // ---- Seed Supervisor Profile ----
            // SupervisorId = 2 matches UserId = 2 (dr.smith@uni.edu)
            if (!context.Supervisors.Any())
            {
                context.Supervisors.Add(new Supervisor
                {
                    SupervisorId = 2,
                    FullName = "Dr. John Smith",
                    SuperDepartment = "Computer Science",
                    CollegeId = 1
                });
                await context.SaveChangesAsync();
            }

            // ---- Seed Company Profile ----
            // CompanyId = 3 matches UserId = 3 (hr@techcorp.com)
            if (!context.Companies.Any())
            {
                context.Companies.Add(new Company
                {
                    CompanyId = 3,
                    CompanyName = "Tech Corp Inc.",
                    ContactInfo = "hr@techcorp.com",
                    Description = "Leading tech firm",
                    Location = "Amman"
                });
                await context.SaveChangesAsync();
            }

            // ---- Seed Student Profile ----
            // StudentId = 4 matches UserId = 4 (student1@uni.edu)
            if (!context.Students.Any())
            {
                context.Students.Add(new Student
                {
                    StudentId = 4,
                    SuperId = null,          // No supervisor assigned yet
                    CollegeId = 1,
                    StDepartment = "Software Engineering",
                    FullName = "Alice Johnson",
                    Gpa = 3.5f
                });
                await context.SaveChangesAsync();
            }
        }

        // ==================== PASSWORD HASHING ====================
        // We NEVER store passwords as plain text. Instead, we "hash" them.
        // Hashing = converting "Password123!" into something like "x4Kf9mQ2..."
        // You can hash a password → but you CANNOT reverse a hash back to the password.
        // To verify a login, we hash the typed password and compare the two hashes.

        /// <summary>
        /// Takes a plain text password and returns its SHA-256 hash.
        /// Example: "Password123!" → "jZae727K08KaOmKSgOaGzww/XVqGr/PKEgIMkjrcbJI="
        /// </summary>
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// Verifies if a typed password matches the stored hash.
        /// Returns true if they match, false if they don't.
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }
    }
}
