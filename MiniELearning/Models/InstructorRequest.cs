namespace MiniELearning.Models;

public class InstructorRequest
{
    public int Id { get; set; }
    public required string ApplicantId { get; set; }
    public string? ReviewedById { get; set; }
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public DateTimeOffset RequestedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ReviewedAt { get; set; }
}
