using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MiniELearning.Data;
using MiniELearning.Models;
using System.Data;

namespace MiniELearning.Controllers;

[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public class CategoriesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.OrderBy(c => c.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return View(new Category { Name = "" });
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int? id, [Bind("Name")] Category input)
    {
        input.Id = id ?? 0;
        if (!ModelState.IsValid) return View(input);
        var category = id is null ? db.Categories.Add(input).Entity : await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        category.Name = input.Name.Trim();
        try
        {
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError(nameof(Category.Name), "Există deja o categorie cu acest nume.");
            return View(input);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        // Keep the usage check and delete atomic because the database FK cascades.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await db.Courses.AnyAsync(c => c.CategoryId == id))
            TempData["Error"] = "Categoria conține cursuri. Mută cursurile înainte de ștergere.";
        else
            await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }
}
