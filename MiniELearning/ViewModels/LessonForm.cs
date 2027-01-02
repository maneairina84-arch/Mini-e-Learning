
using System.ComponentModel.DataAnnotations;
namespace MiniELearning.ViewModels;
public class LessonForm
{
    [Required(ErrorMessage = "Titlul este obligatoriu."), StringLength(200), Display(Name = "Titlu")]
    public string Title { get; set; } = "";
}