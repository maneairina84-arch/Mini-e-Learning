using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class LessonContent
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int Position { get; set; }
    public required ContentKind Kind { get; set; }
    [Required]
    public required string Value { get; set; }
}
