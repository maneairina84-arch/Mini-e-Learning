namespace MiniELearning.Models;

public class LessonProgress
{
    public required string StudentId { get; set; }
    public int CourseId { get; set; }
    public int LessonId { get; set; }
    public DateTimeOffset CompletedAt { get; set; } = DateTimeOffset.UtcNow;
}
