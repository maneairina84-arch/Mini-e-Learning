using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniELearning.Data;
using MiniELearning.Models;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Student,Instructor")]
[AutoValidateAntiforgeryToken]
public class EnrollmentsController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(int courseId)
    {
        var userId = users.GetUserId(User)!;

        var course = await db.Courses.FindAsync(courseId);
        if (course is null || course.Status != ApprovalStatus.Approved) return NotFound();

        db.Enrollments.Add(new Enrollment { StudentId = userId, CourseId = courseId });
        await db.SaveChangesAsync();

        TempData["Message"] = "Te-ai înscris la curs.";
        return RedirectToAction("Details", "Catalog", new { id = courseId });
    }
}