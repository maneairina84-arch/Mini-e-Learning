using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;
using MiniELearning.ViewModels;

namespace MiniELearning.Controllers;

public class CatalogController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, CourseLevel? level, string? sort) {
        var query =  db.Courses.Where(c => c.Status == ApprovalStatus.Approved);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Title.Contains(search));
        if (categoryId != null)
            query = query.Where(c => c.CategoryId == categoryId);
        if (level != null)
            query = query.Where(c => c.Level == level);
        query = sort switch
        {
            "title_desc" => query.OrderByDescending(c => c.Title),
            "newest" => query.OrderByDescending(c => c.Id),
            "capacity" => query.OrderByDescending(c => c.Capacity),
            _ => query.OrderBy(c => c.Title)
        };
        ViewData["Sort"] = sort;
        ViewData["Level"] = level;
        ViewData["Search"] = search;
        ViewData["CategoryId"] = categoryId;
        ViewBag.Categories = await db.Categories.OrderBy(c => c.Name).ToListAsync();
        var courses = await query 
            .Select(r => new CourseCard()
            {
                Id = r.Id,
                Title = r.Title,
                ImageUrl = r.ImageUrl,
                Level = r.Level,
                CategoryName = db.Categories.First(c => c.Id == r.CategoryId).Name,
                Capacity = r.Capacity
            })
            .ToListAsync();
        return View(courses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await db.Courses.FindAsync(id);
        if (course is null) return NotFound();

        var userId = users.GetUserId(User);
        var isOwner = userId != null && course.InstructorId == userId;
        var isAdmin = User.IsInRole("Admin");

        // Cursurile neaprobate sunt vizibile doar proprietarului și adminului.
        if (course.Status != ApprovalStatus.Approved && !isOwner && !isAdmin) return NotFound();

        var enrolled = userId != null &&
                       await db.Enrollments.AnyAsync(e => e.StudentId == userId && e.CourseId == id);
        var canSeeContent = isAdmin || isOwner || enrolled;

        var lessons = await db.Lessons.Where(l => l.CourseId == id).OrderBy(l => l.OrderNumber).ToListAsync();
        var lessonIds = lessons.Select(l => l.Id).ToList();
        var contents = canSeeContent
            ? await db.LessonContents.Where(c => lessonIds.Contains(c.LessonId)).OrderBy(c => c.Position).ToListAsync()
            : [];

        return View(new CourseDetails
        {
            Course = course,
            CategoryName = await db.Categories.Where(c => c.Id == course.CategoryId).Select(c => c.Name).SingleAsync(),
            Lessons = lessons,
            Contents = contents,
            CanSeeContent = canSeeContent,
            IsOwner = isOwner,
            EnrolledCount = await db.Enrollments.CountAsync(c => c.CourseId == course.Id)
        });
    }
}