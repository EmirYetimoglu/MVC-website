using Microsoft.AspNetCore.Mvc;

namespace MvcWebsite.Controllers;

/// <summary>Static pages: the resume page and small JavaScript exercises.</summary>
public class PagesController : Controller
{
    public IActionResult Resume()
    {
        return View();
    }

    public IActionResult Tools()
    {
        return View();
    }
}
