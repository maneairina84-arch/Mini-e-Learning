using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public class Category
{
    public int Id { get; set; }
    [Required, MaxLength(120)]
    public required string Name { get; set; }
}
