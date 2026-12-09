using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class Review
{
    public int Id { get; set; }
    public required string StudentId { get; set; }
    public int CourseId { get; set; }
    public string? Text { get; set; }
    [Range(1, 5)]
    public int? Rating { get; set; }
}
