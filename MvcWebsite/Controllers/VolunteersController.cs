using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWebsite.Data;
using MvcWebsite.Models;

namespace MvcWebsite.Controllers;

/// <summary>Volunteer registration form with server- and client-side validation.</summary>
public class VolunteersController : Controller
{
    private readonly AppDbContext _db;

    public VolunteersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(Availability? availability)
    {
        var query = _db.Volunteers.AsNoTracking();
        if (availability is not null)
        {
            query = query.Where(v => v.Availability == availability);
        }

        ViewData["Availability"] = availability;
        var volunteers = await query.OrderByDescending(v => v.RegisteredAt).ToListAsync();
        return View(volunteers);
    }

    public async Task<IActionResult> Details(int id)
    {
        var volunteer = await _db.Volunteers.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
        return volunteer is null ? NotFound() : View(volunteer);
    }

    public IActionResult Create()
    {
        return View(new Volunteer());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FullName,Email,PhoneNumber,Address,DateOfBirth,SelectedSkills,Availability,PreferredContact")] Volunteer volunteer)
    {
        if (!ModelState.IsValid)
        {
            return View(volunteer);
        }

        volunteer.Skills = string.Join(", ", volunteer.SelectedSkills.Where(s => Volunteer.SkillOptions.Contains(s)).Distinct());
        volunteer.RegisteredAt = DateTime.Now;

        _db.Volunteers.Add(volunteer);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Thank you, {volunteer.FullName}! Your registration was received.";
        return RedirectToAction(nameof(Details), new { id = volunteer.Id });
    }
}
