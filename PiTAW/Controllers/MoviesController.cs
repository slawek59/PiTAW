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

    // Shows the form filled with the movie data
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (await _repository.GetByIdAsync(id) is not Movie movie)
        {
            return NotFound();
        }

        var form = new MovieFormModel
        {
            Title = movie.Title,
            Genre = movie.Genre,
            DurationMinutes = movie.DurationMinutes
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormModel form)
    {
        if (await _repository.GetByIdAsync(id) is not Movie movie)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        movie.Update(form.Title, form.Genre, form.DurationMinutes!.Value);
        await _repository.UpdateAsync(movie);

        return RedirectToAction("Index", "Media");
    }
}
