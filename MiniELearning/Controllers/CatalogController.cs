using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;
using MiniELearning.ViewModels;

namespace MiniELearning.Controllers;

public class CatalogController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var courses = await db.Courses
            .Where(r => r.Status == ApprovalStatus.Approved)
            .OrderBy(r => r.Title)
            .Select(r => new CourseCard()
            {
                Id = r.Id,
                Title = r.Title,
                ImageUrl = r.ImageUrl,
                Level = r.Level,
                CategoryName = db.Categories.First(c => c.Id == r.CategoryId).Name
            })
            .ToListAsync();

        return View(courses);
    }
 
    public async Task<IActionResult> Details(int id)
    {
        var course = await db.Courses
            .Where(r => r.Status == ApprovalStatus.Approved &&  r.Id == id)
            .Select(r => new CourseDetails()
            {
                Id = r.Id,
                Title = r.Title,
                ImageUrl = r.ImageUrl,
                Level = r.Level,
                CategoryName = db.Categories.First(c => c.Id == r.CategoryId).Name,
                Description = r.Description,
                Capacity = r.Capacity,
                InstructorEmail = db.Users.First(u => u.Id == r.InstructorId).Email
            })
            .FirstOrDefaultAsync();

        if (course == null) return NotFound();
        return View(course);
    }
}