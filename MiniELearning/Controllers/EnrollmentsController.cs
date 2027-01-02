using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiniELearning.Data;
using MiniELearning.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Student,Instructor")]
[AutoValidateAntiforgeryToken]
public class EnrollmentsController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    [HttpPost]
    public async Task<IActionResult> Create(int courseId)
    {
        var userId = users.GetUserId(User)!;
        await using var transaction = await db.Database.BeginTransactionAsync();
        var course = await db.Courses
            .FromSql($"SELECT * FROM Courses WITH (UPDLOCK) WHERE Id = {courseId}")
            .SingleOrDefaultAsync();
        if (course is null || course.Status != ApprovalStatus.Approved) return NotFound();
        
        if (course.InstructorId == userId)
        {
            TempData["Error"] = "Nu te poți înscrie la propriul curs.";
            return RedirectToAction("Details", "Catalog", new { id = courseId });
        }

        if (await db.Enrollments.AnyAsync(l => l.StudentId == userId && l.CourseId == courseId))
        {
            TempData["Error"] = "Te-ai înscris deja la acest curs.";
            return RedirectToAction("Details", "Catalog", new { id = courseId });
        }
        
        var enrollmentCount = await db.Enrollments.CountAsync(l => l.CourseId == courseId);
        if (enrollmentCount >= course.Capacity)
        {
            TempData["Error"] = "Nu mai sunt locuri disponibile la acest curs.";
            return RedirectToAction("Details", "Catalog", new { id = courseId });
        }

        db.Enrollments.Add(new Enrollment { StudentId = userId, CourseId = courseId });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();     

        TempData["Message"] = "Te-ai înscris la curs.";
        return RedirectToAction("Details", "Catalog", new { id = courseId });
    }
}