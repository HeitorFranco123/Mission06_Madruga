using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Madruga.Data;
using Mission06_Madruga.Models;

namespace Mission06_Madruga.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext context)
    {
        _context = context;
    }

    // Optional helper page (nice for testing/seeing data)
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToListAsync();

        return View(movies);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateDropdowns();
        return View(new Movie());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        // Optional fields: Edited, LentTo, Notes
        // Required: CategoryId, Title, Year, Director, Rating

        if (!ModelState.IsValid)
        {
            PopulateDropdowns();
            return View(movie);
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmation));
    }

    public IActionResult Confirmation()
    {
        return View();
    }

    private void PopulateDropdowns()
    {
        ViewBag.Categories = new SelectList(_context.Categories.OrderBy(c => c.Name), "CategoryId", "Name");

        var ratings = new List<SelectListItem>
        {
            new() { Value = Rating.G.ToString(), Text = "G" },
            new() { Value = Rating.PG.ToString(), Text = "PG" },
            new() { Value = Rating.PG13.ToString(), Text = "PG-13" },
            new() { Value = Rating.R.ToString(), Text = "R" }
        };
        ViewBag.Ratings = ratings;
    }
}
