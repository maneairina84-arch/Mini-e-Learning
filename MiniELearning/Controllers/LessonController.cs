using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;
using MiniELearning.ViewModels;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Instructor")]
[AutoValidateAntiforgeryToken]
public class LessonsController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    private Task<Course?> OwnedCourse(int courseId)
    {
        var userId = users.GetUserId(User);
        return db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.InstructorId == userId);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int courseId)
    {
        if (await OwnedCourse(courseId) is null) return NotFound();
        ViewBag.CourseId = courseId;
        return View("Edit", new LessonForm());
    }

    [HttpPost]
    public async Task<IActionResult> Create(int courseId, LessonForm input)
    {
        if (await OwnedCourse(courseId) is null) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.CourseId = courseId;
            return View("Edit", input);
        }

        var last = await db.Lessons.Where(l => l.CourseId == courseId)
            .MaxAsync(l => (int?)l.OrderNumber) ?? 0;

        db.Lessons.Add(new Lesson { CourseId = courseId, Title = input.Title.Trim(), OrderNumber = last + 1 });
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Courses", new { id = courseId });
    }
}