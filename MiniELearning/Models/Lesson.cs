using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    [Required, MaxLength(200)]
    public required string Title { get; set; }
    public int OrderNumber { get; set; }
}
