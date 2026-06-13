// ============================================================
// College.cs — THE COLLEGE/UNIVERSITY MODEL
// ============================================================
// This represents the "college" table in the database.
// Stores the colleges/departments within a university.
// Users, students, and supervisors all belong to a college.
// ============================================================

namespace WebApplication1.Models;

public partial class College
{
    // Primary Key — unique ID for this college
    public int CollegeId { get; set; }

    // The college name (e.g., "College of IT")
    public string? CollegeName { get; set; }

    // The university name (e.g., "Jordan University")
    public string? UniName { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // All students who belong to this college
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    // All supervisors who belong to this college
    public virtual ICollection<Supervisor> Supervisors { get; set; } = new List<Supervisor>();

    // All user accounts associated with this college
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
