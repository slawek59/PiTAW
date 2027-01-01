using Microsoft.AspNetCore.Mvc;
using PiTAW.Controllers;
using PiTAW.Core.Domain;
using PiTAW.Models;
using PiTAW.Tests.Unit.Fakes;

namespace PiTAW.Tests.Unit.Controllers;

public class MoviesControllerTests
{
    private readonly FakeMediaRepository _repository = new();
    private readonly MoviesController _controller;

    public MoviesControllerTests()
    {
        _controller = new MoviesController(_repository);
    }

    [Fact]
    public async Task Create_ValidForm_SavesMovieAndRedirectsToList()
    {
        var form = new MovieFormModel { Title = "Heat", Genre = Genre.Thriller, DurationMinutes = 170 };

        var result = await _controller.Create(form);

        var movie = Assert.IsType<Movie>(Assert.Single(_repository.Items));
        Assert.Equal("Heat", movie.Title);
        Assert.Equal(Genre.Thriller, movie.Genre);
        Assert.Equal(170, movie.DurationMinutes);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Media", redirect.ControllerName);
    }

    [Fact]
    public async Task Create_InvalidForm_ShowsFormAgainAndSavesNothing()
    {
        var form = new MovieFormModel { Title = "", DurationMinutes = 170 };
        _controller.ModelState.AddModelError("Title", "Title is required.");

        var result = await _controller.Create(form);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(form, view.Model);
        Assert.Empty(_repository.Items);
    }
}
