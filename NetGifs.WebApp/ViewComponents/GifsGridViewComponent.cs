using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;
using NetGifs.Application.Features.Gifs.Queries.SearchGifs;
using NetGifs.Application.Models.Gifs.ViewModels;
using NetGifs.Infra.Models;

namespace NetGifs.Application.ViewComponents;

public class GifsGridViewComponent : ViewComponent
{
    private readonly IMediator _mediator;
    
    public GifsGridViewComponent(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IViewComponentResult> InvokeAsync(string search = "")
    {
        var query = new SearchGifsQuery { Search = search };
        var result = await _mediator.SendQueryAsync<SearchGifsQuery, Result<List<GifViewModel>>>(query);
        return View(result.Value);
    }
}