using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class AdminController(ApplicationDbContext db) : Controller
{
    public IActionResult Index() => View();

    public async Task<IActionResult> PendingCourses() =>
        View(await db.Courses.Where(c => c.Status == ApprovalStatus.Pending)
            .OrderBy(c => c.Title).ToListAsync());

    [HttpPost]
    public Task<IActionResult> Approve(int id, string? feedback) => Decide(id, ApprovalStatus.Approved, feedback);

    [HttpPost]
    public Task<IActionResult> Reject(int id, string? feedback) => Decide(id, ApprovalStatus.Rejected, feedback);

    private async Task<IActionResult> Decide(int id, ApprovalStatus status, string? feedback)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return NotFound();

        if (status == ApprovalStatus.Rejected && string.IsNullOrWhiteSpace(feedback))
        {
            TempData["Error"] = "Scrie un feedback pentru instructor când respingi un curs.";
            return RedirectToAction(nameof(PendingCourses));
        }

        course.Status = status;
        course.AdminFeedback = string.IsNullOrWhiteSpace(feedback) ? null : feedback.Trim();
        await db.SaveChangesAsync();
        TempData["Message"] = $"Cursul „{course.Title}” a fost marcat: {status.DisplayName()}.";
        return RedirectToAction(nameof(PendingCourses));
    }
}