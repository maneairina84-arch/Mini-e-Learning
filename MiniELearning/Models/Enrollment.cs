namespace MiniELearning.Models;

public class Enrollment
{
    public required string StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTimeOffset EnrolledAt { get; set; } = DateTimeOffset.UtcNow;
}
