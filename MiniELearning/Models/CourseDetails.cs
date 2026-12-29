using MiniELearning.Models;

namespace MiniELearning.ViewModels;

public class CourseDetails
{
    public required Course Course { get; set; }
    public string CategoryName { get; set; } = "";
    public List<Lesson> Lessons { get; set; } = [];
    public List<LessonContent> Contents { get; set; } = [];
    public bool CanSeeContent { get; set; }
    public bool IsOwner { get; set; }
    public int EnrolledCount { get; set; }
}