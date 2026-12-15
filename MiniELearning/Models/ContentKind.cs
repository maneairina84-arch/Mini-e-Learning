using System.ComponentModel.DataAnnotations;

namespace MiniELearning.Models;

public enum ContentKind
{
    [Display(Name = "Text")]Text,
    [Display(Name = "Imagine")] Image, 
    [Display(Name = "Videoclip")] Video

}