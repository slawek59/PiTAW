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

    [Fact]
    public async Task Edit_ExistingMovie_FillsFormWithItsData()
    {
        var movie = await AddMovieAsync();

        var result = await _controller.Edit(movie.Id);

        var view = Assert.IsType<ViewResult>(result);
        var form = Assert.IsType<MovieFormModel>(view.Model);
        Assert.Equal("Inception", form.Title);
        Assert.Equal(Genre.SciFi, form.Genre);
        Assert.Equal(148, form.DurationMinutes);
    }

    [Fact]
    public async Task Edit_ValidForm_ChangesMovieAndRedirectsToList()
    {
        var movie = await AddMovieAsync();
        var form = new MovieFormModel { Title = "Heat", Genre = Genre.Thriller, DurationMinutes = 170 };

        var result = await _controller.Edit(movie.Id, form);

        Assert.Equal("Heat", movie.Title);
        Assert.Equal(Genre.Thriller, movie.Genre);
        Assert.Equal(170, movie.DurationMinutes);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Media", redirect.ControllerName);
    }

    [Fact]
    public async Task Edit_InvalidForm_ShowsFormAgainAndChangesNothing()
    {
        var movie = await AddMovieAsync();
        var form = new MovieFormModel { Title = "", DurationMinutes = 170 };
        _controller.ModelState.AddModelError("Title", "Title is required.");

        var result = await _controller.Edit(movie.Id, form);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(form, view.Model);
        Assert.Equal("Inception", movie.Title);
        Assert.Equal(148, movie.DurationMinutes);
    }

    [Fact]
    public async Task Edit_UnknownId_ReturnsNotFound()
    {
        var form = new MovieFormModel { Title = "Heat", DurationMinutes = 170 };

        Assert.IsType<NotFoundResult>(await _controller.Edit(999));
        Assert.IsType<NotFoundResult>(await _controller.Edit(999, form));
    }

    [Fact]
    public async Task Edit_Series_ReturnsNotFound()
    {
        var series = new Series("Dark", Genre.SciFi, 26, 55);
        await _repository.AddAsync(series);

        Assert.IsType<NotFoundResult>(await _controller.Edit(series.Id));
    }

    private async Task<Movie> AddMovieAsync()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        await _repository.AddAsync(movie);
        return movie;
    }
}
