namespace MiniELearning.ViewModels;

public class InstructorRequestRow
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public DateTimeOffset RequestedAt { get; set; }
}