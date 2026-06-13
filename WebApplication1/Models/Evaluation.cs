// ============================================================
// Evaluation.cs — THE STUDENT EVALUATION MODEL
// ============================================================
// This represents the "evaluation" table in the database.
// After a student finishes their internship, a supervisor or company
// fills out an evaluation form rating their performance.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class Evaluation
{
    // Primary Key — auto-generated ID for each evaluation
    [Key]
    [Column("eval_id")]
    public int EvalId { get; set; }

    // Foreign Key — which student is being evaluated
    [Column("student_id")]
    public int? StudentId { get; set; }

    // Foreign Key — which company did the evaluation
    [Column("comp_id")]
    public int? CompId { get; set; }

    // Foreign Key — which supervisor did the evaluation
    [Column("super_id")]
    public int? SuperId { get; set; }

    // ===== EVALUATION CRITERIA =====
    // Each criterion is rated as a string (e.g., "Excellent", "Good", "Average", "Poor")

    [Column("performance_level")]
    public string? PerformanceLevel { get; set; }    // Overall performance rating

    [Column("responsibility")]
    public string? Responsibility { get; set; }      // How responsible was the student

    [Column("punctuality")]
    public string? Punctuality { get; set; }         // Did they show up on time

    [Column("accuracy")]
    public string? Accuracy { get; set; }            // How accurate was their work

    [Column("teamwork")]
    public string? Teamwork { get; set; }            // How well did they work in a team

    [Column("adaptability")]
    public string? Adaptability { get; set; }        // How well did they adapt to the workplace

    [Column("skill_acquisition")]
    public string? SkillAcquisition { get; set; }    // Did they learn new skills

    [Column("overall_completion")]
    public string? OverallCompletion { get; set; }   // Did they complete their assigned tasks

    [Column("comments")]
    public string? Comments { get; set; }            // Free-text comments from the evaluator

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }         // When the evaluation was submitted

    // ===== NAVIGATION PROPERTIES =====

    [ForeignKey("StudentId")]
    public virtual Student? Student { get; set; }    // The student being evaluated

    [ForeignKey("CompId")]
    public virtual Company? Comp { get; set; }       // The company that evaluated

    [ForeignKey("SuperId")]
    public virtual Supervisor? Super { get; set; }   // The supervisor that evaluated
}
