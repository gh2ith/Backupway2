// ============================================================
// Report.cs — THE WEEKLY REPORT MODEL
// ============================================================
// This represents the "report" table in the database.
// During an internship, students submit weekly reports describing
// what they did, what tools they used, and how many hours they worked.
// ============================================================

using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public partial class Report
{
    // Primary Key — unique ID for this report
    public int ReportId { get; set; }

    // Foreign Key — which company this report is about
    public int? CompId { get; set; }

    // Foreign Key — which supervisor oversees this report
    public int? SuperId { get; set; }

    // What tasks the student worked on this week (free text)
    public string? Task { get; set; }

    // What tools/technologies the student used (e.g., "C#, Visual Studio, MySQL")
    public string? Tools { get; set; }

    // How many hours the student worked this week
    public int? NumberOfHours { get; set; }

    // Which week of the internship this report covers (1, 2, 3, etc.)
    [Column("week_number")]
    public int? WeekNumber { get; set; }

    // Foreign Key — which student wrote this report
    [Column("student_id")]
    public int? StudentId { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // The company this report is associated with
    public virtual Company? Comp { get; set; }

    // Students linked to this report (via the old ReportId foreign key in student table)
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    // The supervisor who reviews this report
    public virtual Supervisor? Super { get; set; }

    // The student who wrote this report (via the StudentId column)
    [ForeignKey("StudentId")]
    public virtual Student? Student { get; set; }
}
