// ============================================================
// Application.cs — THE INTERNSHIP APPLICATION MODEL
// ============================================================
// This represents the "application" table in the database.
// When a STUDENT applies to an INTERNSHIP posted by a COMPANY,
// a new row is created here linking them together.
//
// Think of it as a "join" between Student and InternshipOpportunity.
//
// STATUS VALUES:
//   null = Pending (waiting for company to review)
//   1    = Approved (student was accepted)
//   0    = Rejected (student was not accepted)
// ============================================================

namespace WebApplication1.Models;

public partial class Application
{
    // Primary Key — unique ID for this application
    public int ApplicationId { get; set; }

    // Foreign Key — which supervisor oversees this application (if assigned)
    public int? SuperId { get; set; }

    // Foreign Key — which internship post the student applied to
    public int? InternshipId { get; set; }

    // Foreign Key — which student submitted this application
    public int? StdId { get; set; }

    // Foreign Key — which company owns the internship post
    public int? CompId { get; set; }

    // The application's status: null=Pending, 1=Approved, 0=Rejected
    public sbyte? Status { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // The company this application was sent to
    public virtual Company? Comp { get; set; }

    // The internship post this application is for
    public virtual InternshipOpportunity? Internship { get; set; }

    // The student who submitted this application
    public virtual Student? Std { get; set; }

    // The supervisor overseeing this application
    public virtual Supervisor? Super { get; set; }
}
