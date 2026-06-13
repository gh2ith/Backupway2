// ============================================================
// InternshipOpportunity.cs — THE INTERNSHIP POST MODEL
// ============================================================
// This represents the "internship_opportunity" table in the database.
// When a COMPANY wants to hire interns, they create a post here.
// Students browse these posts and submit applications.
// ============================================================

namespace WebApplication1.Models;

public partial class InternshipOpportunity
{
    // Primary Key — unique ID for this internship post
    public int InternshipId { get; set; }

    // Foreign Key — which company created this post
    public int? CompanyId { get; set; }

    // Foreign Key — which supervisor is assigned to this internship
    public int? SuperId { get; set; }

    // The job title (e.g., "Software Engineering Intern")
    public string? Title { get; set; }

    // Description of the role and responsibilities
    public string? Description { get; set; }

    // The deadline for students to apply
    public DateTime? Deadline { get; set; }

    // What skills/qualifications are required
    public string? Requirments { get; set; }

    // Foreign Key — a student linked to this internship (after being accepted)
    public int? StdId { get; set; }

    // Whether the post is closed (true = no more applications accepted)
    public bool? IsClosed { get; set; }

    // How many intern positions are available
    public int? Capacity { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // All applications submitted for this internship
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    // The company that created this post
    public virtual Company? Company { get; set; }

    // The student assigned to this internship
    public virtual Student? Std { get; set; }

    // The supervisor overseeing this internship
    public virtual Supervisor? Super { get; set; }
}
