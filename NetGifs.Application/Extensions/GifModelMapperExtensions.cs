using NetGifs.Application.Models.Gifs.ViewModels;
using NetGifs.Infra.DTOs;

namespace NetGifs.Application.Extensions;

public static class GifModelMapperExtensions
{
    public static List<GifViewModel> ToViewModel(this List<DataDTO> from)
    {
        return from.Select(d => new GifViewModel
        {
            Id = d.Id,
            Title = d.Title,
            Url = d.Url,
            Src = d.Images.FixedWidth.WebP ?? d.Images.Original.Url
        }).ToList();
    }
}