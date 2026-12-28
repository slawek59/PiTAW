using Microsoft.AspNetCore.Mvc;
using PiTAW.Core.Repositories;

namespace PiTAW.Controllers;

public class MediaController : Controller
{
    private readonly IMediaRepository _repository;

    public MediaController(IMediaRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _repository.GetAllAsync();
        return View(items);
    }
}
