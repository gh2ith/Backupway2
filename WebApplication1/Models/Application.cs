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
//   1    = Accepted (auto-accepted when student applies)
//   2    = Rejected (admin rejected)
//   3    = Terminated (admin terminated the internship)
//   0    = Pending (legacy — should not occur in new flow)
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

    // The application's status: 1=Accepted (auto), 2=Rejected, 3=Terminated, 0=Pending (legacy)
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
