using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Instructor")]
[AutoValidateAntiforgeryToken]
public class LessonContentsController(
    ApplicationDbContext db, UserManager<ApplicationUser> users, IWebHostEnvironment env) : Controller
{
    private Task<Lesson?> OwnedLesson(int id)
    {
        var userId = users.GetUserId(User);
        return db.Lessons.FirstOrDefaultAsync(l => l.Id == id
            && db.Courses.Any(c => c.Id == l.CourseId && c.InstructorId == userId));
    }

    private async Task Add(int lessonId, ContentKind kind, string value)
    {
        var last = await db.LessonContents.Where(c => c.LessonId == lessonId)
            .MaxAsync(c => (int?)c.Position) ?? 0;
        db.LessonContents.Add(new LessonContent
            { LessonId = lessonId, Kind = kind, Value = value, Position = last + 1 });
        await db.SaveChangesAsync();
    }

    private IActionResult Back(int lessonId) =>
        RedirectToAction(nameof(Index), new { lessonId });

    public async Task<IActionResult> Index(int lessonId)
    {
        var lesson = await OwnedLesson(lessonId);
        if (lesson is null) return NotFound();

        ViewBag.LessonId = lesson.Id;
        ViewBag.LessonTitle = lesson.Title;
        ViewBag.CourseId = lesson.CourseId;
        var contents = await db.LessonContents.Where(c => c.LessonId == lessonId)
            .OrderBy(c => c.Position).ToListAsync();
        return View(contents);
    }

    [HttpPost]
    public async Task<IActionResult> AddText(int lessonId, string? text)
    {
        if (await OwnedLesson(lessonId) is null) return NotFound();
        if (string.IsNullOrWhiteSpace(text) || text.Length > 5000)
        {
            TempData["Error"] = "Textul e obligatoriu și are maximum 5000 de caractere.";
            return Back(lessonId);
        }
        await Add(lessonId, ContentKind.Text, text.Trim());
        return Back(lessonId);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = users.GetUserId(User);
        var content = await db.LessonContents.FirstOrDefaultAsync(c => c.Id == id
            && db.Lessons.Any(l => l.Id == c.LessonId
                && db.Courses.Any(co => co.Id == l.CourseId && co.InstructorId == userId)));
        if (content is null) return NotFound();

        if (content.Value.StartsWith("/uploads/"))
        {
            var physical = Path.Combine(env.WebRootPath, content.Value.TrimStart('/'));
            if (System.IO.File.Exists(physical)) System.IO.File.Delete(physical);
        }
        db.LessonContents.Remove(content);
        await db.SaveChangesAsync();
        return Back(content.LessonId);
    }
}