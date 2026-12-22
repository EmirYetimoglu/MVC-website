using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWebsite.Data;
using MvcWebsite.Models;

namespace MvcWebsite.Controllers;

/// <summary>Full create / read / update / delete for departments, stored with EF Core.</summary>
public class DepartmentsController : Controller
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var departments = await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentName)
            .ToListAsync();
        return View(departments);
    }

    public IActionResult Create()
    {
        return View(new Department());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DepartmentName,ManagerName")] Department department)
    {
        await CheckNameIsUniqueAsync(department);
        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Department \"{department.DepartmentName}\" was added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        return department is null ? NotFound() : View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,DepartmentName,ManagerName")] Department department)
    {
        if (id != department.Id)
        {
            return BadRequest();
        }

        await CheckNameIsUniqueAsync(department);
        if (!ModelState.IsValid)
        {
            return View(department);
        }

        var existing = await _db.Departments.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.DepartmentName = department.DepartmentName;
        existing.ManagerName = department.ManagerName;
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Department \"{existing.DepartmentName}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var department = await _db.Departments.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        return department is null ? NotFound() : View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department is not null)
        {
            _db.Departments.Remove(department);
            await _db.SaveChangesAsync();
            TempData["Message"] = $"Department \"{department.DepartmentName}\" was deleted.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CheckNameIsUniqueAsync(Department department)
    {
        var name = department.DepartmentName?.Trim() ?? "";
        department.DepartmentName = name;
        department.ManagerName = department.ManagerName?.Trim() ?? "";

        var taken = await _db.Departments.AnyAsync(d => d.DepartmentName == name && d.Id != department.Id);
        if (taken)
        {
            ModelState.AddModelError(nameof(Department.DepartmentName), "A department with this name already exists.");
        }
    }
}
