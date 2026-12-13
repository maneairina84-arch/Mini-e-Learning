using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Student,Instructor")]
public class MyCoursesController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}