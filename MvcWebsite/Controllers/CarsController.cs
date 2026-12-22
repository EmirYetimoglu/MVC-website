using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWebsite.Data;
using MvcWebsite.Models;

namespace MvcWebsite.Controllers;

public class CarsController : Controller
{
    private readonly AppDbContext _db;

    public CarsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CarType? type)
    {
        var query = _db.Cars.AsNoTracking();
        if (type is not null)
        {
            query = query.Where(c => c.CarType == type);
        }

        ViewData["Type"] = type;
        var cars = await query.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync();
        return View(cars);
    }

    public IActionResult Create()
    {
        return View(new Car());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Brand,Model,CarType,Year,Price")] Car car)
    {
        if (!ModelState.IsValid)
        {
            return View(car);
        }

        car.Brand = car.Brand.Trim();
        car.Model = car.Model.Trim();
        _db.Cars.Add(car);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"{car.Brand} {car.Model} was added.";
        return RedirectToAction(nameof(Index));
    }
}
