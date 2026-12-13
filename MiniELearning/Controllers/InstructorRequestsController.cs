using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MiniELearning.Controllers;

public class InstructorRequestsController : Controller
{

    [Authorize(Roles = "Student")]
    public IActionResult Index()
    {
        if(User.IsInRole("Instructor")) 
            return RedirectToAction("Index", "Home");
        return View();
    }
}