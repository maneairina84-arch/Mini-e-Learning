using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniELearning.Models;

namespace MiniELearning.ViewModels;

public class CourseForm
{
    [Required, StringLength(200), Display(Name = "Titlu")]
    public string Title { get; set; } = "";

    [Required, Display(Name = "Descriere")]
    public string Description { get; set; } = "";

    [Required, Url, Display(Name = "Adresa imaginii")]
    public string ImageUrl { get; set; } = "";

    [Range(1, int.MaxValue), Display(Name = "Capacitate")]
    public int Capacity { get; set; } = 1;

    [Required, EnumDataType(typeof(CourseLevel)), Display(Name = "Nivel")]
    public CourseLevel? Level { get; set; }

    [Range(1, int.MaxValue), Display(Name = "Categorie")]
    public int CategoryId { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}
