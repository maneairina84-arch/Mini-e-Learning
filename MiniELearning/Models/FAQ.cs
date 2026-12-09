using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class FAQ
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    [Required]
    public required string Question { get; set; }
    [Required]
    public required string Answer { get; set; }
}
