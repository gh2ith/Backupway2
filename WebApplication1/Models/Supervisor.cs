// ============================================================
// Supervisor.cs — THE SUPERVISOR PROFILE MODEL
// ============================================================
// This represents the "supervisor" table in the database.
// Supervisors are university staff who oversee students during internships.
//
// IMPORTANT: SupervisorId = UserId from the user table.
// So if a user has UserId=2 and Role="Supervisor", there's a matching
// row here with SupervisorId=2.
// ============================================================

namespace WebApplication1.Models;

public partial class Supervisor
{
    // Primary Key — same value as UserId in the user table
    public int SupervisorId { get; set; }

    // The supervisor's full name
    public string? FullName { get; set; }

    // The supervisor's department (e.g., "Computer Science")
    public string? SuperDepartment { get; set; }

    // Foreign Key — which college the supervisor belongs to
    public int? CollegeId { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // All applications this supervisor is linked to
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    // The college this supervisor belongs to
    public virtual College? College { get; set; }

    // Internship opportunities this supervisor oversees
    public virtual ICollection<InternshipOpportunity> InternshipOpportunities { get; set; } = new List<InternshipOpportunity>();

    // Weekly reports submitted under this supervisor
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    // All students assigned to this supervisor
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
