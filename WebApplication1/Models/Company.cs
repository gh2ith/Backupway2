// ============================================================
// Company.cs — THE COMPANY PROFILE MODEL
// ============================================================
// This represents the "company" table in the database.
// Stores info about companies that post internship opportunities.
//
// IMPORTANT: CompanyId = UserId from the user table.
// So if a user has UserId=3 and Role="Company", there's a matching
// row here with CompanyId=3.
// ============================================================

namespace WebApplication1.Models;

public partial class Company
{
    // Primary Key — same value as UserId in the user table
    public int CompanyId { get; set; }

    // The company's display name (e.g., "Tech Corp Inc.")
    public string? CompanyName { get; set; }

    // Contact info (e.g., email or phone)
    public string? ContactInfo { get; set; }

    // A short description of what the company does
    public string? Description { get; set; }

    // Where the company is located (e.g., "Amman")
    public string? Location { get; set; }

    // ===== NAVIGATION PROPERTIES =====

    // All internship applications submitted TO this company
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    // All internship posts created by this company
    public virtual ICollection<InternshipOpportunity> InternshipOpportunities { get; set; } = new List<InternshipOpportunity>();

    // All weekly reports associated with this company
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
