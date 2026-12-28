using MiniELearning.Models;

namespace MiniELearning.ViewModels;

public class CourseCard
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public CourseLevel Level { get; set; }
    public string? CategoryName { get; set; }
    public int Capacity { get; set; }
}