using Microsoft.AspNetCore.Mvc;
using PiTAW.Core.Domain;
using PiTAW.Core.Repositories;
using PiTAW.Models;

namespace PiTAW.Controllers;

public class MoviesController : Controller
{
    private readonly IMediaRepository _repository;

    public MoviesController(IMediaRepository repository)
    {
        _repository = repository;
    }

    // Shows an empty form
    [HttpGet]
    public IActionResult Create()
    {
        return View(new MovieFormModel());
    }

    // Handles the submitted form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var movie = new Movie(form.Title, form.Genre, form.DurationMinutes!.Value);
        await _repository.AddAsync(movie);

        return RedirectToAction("Index", "Media");
    }
}
