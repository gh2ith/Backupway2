// ============================================================
// Student.cs — THE STUDENT PROFILE MODEL
// ============================================================
// This represents the "student" table in the database.
// It stores extra info about users who have Role = "Student".
//
// IMPORTANT: StudentId = UserId from the user table.
// So if a user has UserId=4 and Role="Student", there's a matching
// row here with StudentId=4.
// ============================================================

namespace WebApplication1.Models;

public partial class Student
{
    // Primary Key — same value as UserId in the user table
    public int StudentId { get; set; }

    // Foreign Key — which supervisor is assigned to this student (nullable = not yet assigned)
    public int? SuperId { get; set; }

    // Foreign Key — link to the student's weekly report
    public int? ReportId { get; set; }

    // Foreign Key — which college the student belongs to
    public int? CollegeId { get; set; }

    // The student's department (e.g., "Software Engineering", "Computer Science")
    public string? StDepartment { get; set; }

    // The student's full name
    public string? FullName { get; set; }

    // Grade Point Average (e.g., 3.5 out of 4.0)
    public float? Gpa { get; set; }

    // Resume — currently stored as an int (could be a file ID)
    public int? Resume { get; set; }

    // ===== NAVIGATION PROPERTIES =====
    // These let you access related data without writing separate database queries.
    // Entity Framework automatically fills these in using the foreign keys above.

    // All internship applications this student has submitted
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    // The college this student belongs to
    public virtual College? College { get; set; }

    // Internship opportunities linked to this student
    public virtual ICollection<InternshipOpportunity> InternshipOpportunities { get; set; } = new List<InternshipOpportunity>();

    // The student's weekly report
    public virtual Report? Report { get; set; }

    // The supervisor assigned to this student
    public virtual Supervisor? Super { get; set; }
}
