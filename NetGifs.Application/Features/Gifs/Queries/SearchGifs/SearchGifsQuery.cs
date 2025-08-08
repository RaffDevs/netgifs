using Cortex.Mediator.Queries;
using NetGifs.Application.Models.Gifs.ViewModels;
using NetGifs.Infra.Models;

namespace NetGifs.Application.Features.Gifs.Queries.SearchGifs;

public class SearchGifsQuery : IQuery<Result<List<GifViewModel>>>
{
    public string Search { get; set; } = string.Empty;
}