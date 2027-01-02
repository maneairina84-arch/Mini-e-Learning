using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniELearning.Data;
using MiniELearning.Models;
using Microsoft.EntityFrameworkCore;
namespace MiniELearning.Controllers;

[Authorize(Roles = "Student,Instructor")]
public class MyCoursesController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var studentId = users.GetUserId(User)!;
        var courses = await db.Courses
            .Where(b => db.Enrollments.Any(l => l.CourseId == b.Id && l.StudentId == studentId))
            .ToListAsync();
        return View(courses);
    }
}