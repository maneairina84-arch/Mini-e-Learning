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
    private Task<Lesson?> OwnedLesson(int id)
    {
        var userId = users.GetUserId(User);
        return db.Lessons.FirstOrDefaultAsync(l => l.Id == id
                                                   && db.Courses.Any(c => c.Id == l.CourseId && c.InstructorId == userId));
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
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var lesson = await OwnedLesson(id);
        if (lesson is null) return NotFound();
        ViewBag.CourseId = lesson.CourseId;
        return View(new LessonForm { Title = lesson.Title });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, LessonForm input)
    {
        var lesson = await OwnedLesson(id);
        if (lesson is null) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.CourseId = lesson.CourseId;
            return View(input);
        }

        lesson.Title = input.Title.Trim();
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "Courses", new { id = lesson.CourseId });
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var lesson = await OwnedLesson(id);
        if (lesson is null) return NotFound();

        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.LessonProgress.Where(p => p.LessonId == id).ExecuteDeleteAsync();
        await db.LessonContents.Where(c => c.LessonId == id).ExecuteDeleteAsync();
        await db.Lessons.Where(l => l.Id == id).ExecuteDeleteAsync();
        await transaction.CommitAsync();

        return RedirectToAction("Details", "Courses", new { id = lesson.CourseId });
    }
    [HttpPost]
    public Task<IActionResult> MoveUp(int id) => Move(id, -1);

    [HttpPost]
    public Task<IActionResult> MoveDown(int id) => Move(id, 1);

    private async Task<IActionResult> Move(int id, int direction)
    {
        var lesson = await OwnedLesson(id);
        if (lesson is null) return NotFound();

        var neighbour = direction < 0
            ? await db.Lessons
                .Where(l => l.CourseId == lesson.CourseId && l.OrderNumber < lesson.OrderNumber)
                .OrderByDescending(l => l.OrderNumber)
                .FirstOrDefaultAsync()
            : await db.Lessons
                .Where(l => l.CourseId == lesson.CourseId && l.OrderNumber > lesson.OrderNumber)
                .OrderBy(l => l.OrderNumber)
                .FirstOrDefaultAsync();

        if (neighbour is not null)
        {
            (lesson.OrderNumber, neighbour.OrderNumber) = (neighbour.OrderNumber, lesson.OrderNumber);
            await db.SaveChangesAsync();
        }

        return RedirectToAction("Details", "Courses", new { id = lesson.CourseId });
    }
}
