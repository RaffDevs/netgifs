using Cortex.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetGifs.Application.Features.Gifs.Queries.SearchGifs;
using NetGifs.Application.Models.Gifs.ViewModels;
using NetGifs.Infra.Models;

namespace NetGifs.WebApp.Controllers;

[Authorize]
public class GifsController : Controller
{
    private readonly IMediator _mediator;

    public GifsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public async Task<IActionResult> Index()
    {
        var query = new SearchGifsQuery();
        var result = await _mediator.SendQueryAsync<SearchGifsQuery, Result<List<GifViewModel>>>(query);
        return View(result.Value);
    }

    public IActionResult Grid(string search)
    {
        return ViewComponent("GifsGrid", new { search });
    }
}