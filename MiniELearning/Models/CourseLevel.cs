using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public enum CourseLevel
{
    [Display(Name = "Începător")] Beginner,
    [Display(Name = "Mediu")] Intermediate,
    [Display(Name = "Avansat")] Advanced
}