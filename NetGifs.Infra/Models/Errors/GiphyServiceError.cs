using NetGifs.Domain.Models;

namespace NetGifs.Infra.Models.Errors;

public class GiphyServiceError : NetGifsError
{
    private string _details { get; set; }

    public GiphyServiceError(string details) : base()
    {
        _details = details;
        Message = $"Error fetching gifs: {_details}";
    }
    protected override string Message { get; }
}