using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWebsite.Data;
using MvcWebsite.Models;

namespace MvcWebsite.Controllers;

/// <summary>Hardware store inventory with search, category filter and sorting done in the database query.</summary>
public class InventoryController : Controller
{
    private readonly AppDbContext _db;

    public InventoryController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, string? category, string sort = "name", bool inStockOnly = false)
    {
        var query = _db.InventoryItems.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(i => EF.Functions.Like(i.Name, pattern) || EF.Functions.Like(i.ItemCode, pattern));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(i => i.Category == category);
        }

        if (inStockOnly)
        {
            query = query.Where(i => i.Stock > 0);
        }

        query = sort switch
        {
            "price_asc" => query.OrderBy(i => i.Price),
            "price_desc" => query.OrderByDescending(i => i.Price),
            "stock" => query.OrderBy(i => i.Stock),
            _ => query.OrderBy(i => i.Name)
        };

        var model = new InventoryIndexViewModel
        {
            Search = search,
            Category = category,
            Sort = sort,
            InStockOnly = inStockOnly,
            Items = await query.ToListAsync(),
            Categories = await _db.InventoryItems
                .Select(i => i.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync()
        };

        return View(model);
    }
}
