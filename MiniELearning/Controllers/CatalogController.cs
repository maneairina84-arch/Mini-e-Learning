using Microsoft.AspNetCore.Mvc;

namespace MiniELearning.Controllers;

public class CatalogController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}