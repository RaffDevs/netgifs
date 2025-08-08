using Cortex.Mediator.Queries;
using NetGifs.Application.Extensions;
using NetGifs.Application.Models.Gifs.ViewModels;
using NetGifs.Infra.Models;
using NetGifs.Infra.Services;

namespace NetGifs.Application.Features.Gifs.Queries.SearchGifs;

public class SearchGifsQueryHandler : IQueryHandler<SearchGifsQuery, Result<List<GifViewModel>>>
{
    private readonly GiphyService _giphyService;

    public SearchGifsQueryHandler(GiphyService giphyService)
    {
        _giphyService = giphyService;
    }

    public async Task<Result<List<GifViewModel>>> Handle(SearchGifsQuery query, CancellationToken cancellationToken)
    {
        var result = await _giphyService.GetGiphyGifs(query.Search);

        if (!result.IsSuccess)
        {
            return Result<List<GifViewModel>>.Failure(result.Errors.First(), result.InnerException);
        }

        var gifs = result.Value.Data.ToViewModel();
        return Result<List<GifViewModel>>.Success(gifs);
    }
}