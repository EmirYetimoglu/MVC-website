using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWebsite.Data;
using MvcWebsite.Models;

namespace MvcWebsite.Controllers;

/// <summary>Job application form; after submitting, the applicant sees a summary page.</summary>
public class JobApplicationsController : Controller
{
    private readonly AppDbContext _db;

    public JobApplicationsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var applications = await _db.JobApplications
            .AsNoTracking()
            .OrderByDescending(a => a.SubmittedAt)
            .ToListAsync();
        return View(applications);
    }

    public async Task<IActionResult> Details(int id)
    {
        var application = await _db.JobApplications.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return application is null ? NotFound() : View(application);
    }

    public IActionResult Create()
    {
        return View(new JobApplication { Country = "Turkey" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,JobTitle,DesiredSalary,Email,Address,DateOfBirth,Country,AcceptTerms,ConfirmAccuracy")]
        JobApplication application)
    {
        if (!ModelState.IsValid)
        {
            return View(application);
        }

        application.SubmittedAt = DateTime.Now;
        _db.JobApplications.Add(application);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Your application was submitted.";
        return RedirectToAction(nameof(Details), new { id = application.Id });
    }
}
