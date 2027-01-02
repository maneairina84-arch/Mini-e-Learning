using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;
using MiniELearning.ViewModels;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Instructor")]
[AutoValidateAntiforgeryToken]
public class CoursesController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    private IQueryable<Course> MyCourses => db.Courses.Where(c => c.InstructorId == users.GetUserId(User));

    public async Task<IActionResult> Index() => View(await MyCourses.OrderBy(c => c.Title).ToListAsync());

    public async Task<IActionResult> Details(int id)
    {
        var course = await MyCourses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound();
        ViewBag.CategoryName = await db.Categories.Where(c => c.Id == course.CategoryId).Select(c => c.Name).SingleAsync();
        ViewBag.Lessons = await db.Lessons
            .Where(l => l.CourseId == id)
            .OrderBy(l => l.OrderNumber)
            .ToListAsync();
        return View(course);
    }

    private async Task<IActionResult> Form(CourseForm input)
    {
        input.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View("Edit", input);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return await Form(new CourseForm());
        var course = await MyCourses.FirstOrDefaultAsync(c => c.Id == id);
        if (course is null) return NotFound();
        return await Form(new CourseForm {
            Title = course.Title, Description = course.Description, ImageUrl = course.ImageUrl,
            Capacity = course.Capacity, CategoryId = course.CategoryId, Level = course.Level
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int? id, CourseForm input)
    {
        var course = id is null ? null : await MyCourses.FirstOrDefaultAsync(c => c.Id == id);
        if (id.HasValue && course is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            ModelState.AddModelError(nameof(input.CategoryId), "Selectează o categorie existentă.");
        if (!Uri.TryCreate(input.ImageUrl, UriKind.Absolute, out var image) || image.Scheme is not ("http" or "https"))
            ModelState.AddModelError(nameof(input.ImageUrl), "Introdu o adresă HTTP sau HTTPS pentru imagine.");
        if (!ModelState.IsValid) return await Form(input);

        if (course is null)
        {
            course = new Course { InstructorId = users.GetUserId(User)!, Title = input.Title.Trim(),
                Description = input.Description.Trim(), ImageUrl = input.ImageUrl.Trim(), Level = input.Level!.Value };
            db.Courses.Add(course);
        }
        else
        {
            course.Title = input.Title.Trim();
            course.Description = input.Description.Trim();
            course.ImageUrl = input.ImageUrl.Trim();
            course.Level = input.Level!.Value;
            
            course.Status = ApprovalStatus.Pending;
            course.AdminFeedback = null;
        }
        course.CategoryId = input.CategoryId;
        course.Capacity = input.Capacity;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            ModelState.AddModelError("", "Datele nu mai sunt valide. Verifică selecția categoriei.");
            return await Form(input);
        }
        return RedirectToAction(nameof(Details), new { course.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await MyCourses.Where(c => c.Id == id).ExecuteDeleteAsync();
        return RedirectToAction(nameof(Index));
    }
}
