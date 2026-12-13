using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniELearning.Data;
using MiniELearning.Models;

namespace MiniELearning.Controllers;

public class InstructorRequestsController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{

    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Index()

    {
        if (User.IsInRole("Instructor"))
        {
            return RedirectToAction("Index", "Home");
        }

        var userId = users.GetUserId(User);

        var request = await db.InstructorRequests
            .Where(r => r.ApplicantId == userId)
            .OrderByDescending(r => r.RequestedAt)
            .FirstOrDefaultAsync();


        return View(request);
    }
    
    [ValidateAntiForgeryToken]
    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Create()
    {
        var userId = users.GetUserId(User)!;

        var exists = await db.InstructorRequests
            .AnyAsync(r => r.ApplicantId == userId && r.Status == ApprovalStatus.Pending);
        if (exists)
            return RedirectToAction(nameof(Index));

        var request = new InstructorRequest { ApplicantId = userId };

        db.InstructorRequests.Add(request);
        await db.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Pending()

    {
        var requests = await db.InstructorRequests
            .Where(r => r.Status == ApprovalStatus.Pending)
            .OrderBy(r => r.RequestedAt)
            .ToListAsync();
        
        return View(requests);
    }
}