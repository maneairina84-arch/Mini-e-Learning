using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class Course
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public required string InstructorId { get; set; }
    [Required, MaxLength(200)]
    public required string Title { get; set; }
    [Required]
    public required string Description { get; set; }
    [Required]
    public required string ImageUrl { get; set; }
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    public required CourseLevel Level { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public string? AdminFeedback { get; set; }
}
