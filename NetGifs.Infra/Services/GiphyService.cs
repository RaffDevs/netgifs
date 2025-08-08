using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using NetGifs.Domain.Models;
using NetGifs.Infra.DTOs;
using NetGifs.Infra.Models;
using NetGifs.Infra.Models.Errors;

namespace NetGifs.Infra.Services;

public class GiphyService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly string _apiKey;

    public GiphyService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _apiKey = configuration["Giphy:ApiKey"];
    }

    public async Task<Result<GiphyResponseDTO>> GetGiphyGifs(string search = "")
    {
        try
        {
            var client = _httpClientFactory.CreateClient("Giphy");
            var stringUri = GiphyQueryBuilder(client.BaseAddress.ToString(), search);
            var uri = new Uri(stringUri);
            var response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadFromJsonAsync<GiphyResponseDTO>();
                return Result<GiphyResponseDTO>.Success(content);
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                return Result<GiphyResponseDTO>.Failure(new GiphyServiceError(content), null);
            }
        }
        catch (Exception ex)
        {
            return Result<GiphyResponseDTO>.Failure(new GiphyServiceError(ex.Message), ex);
        }
    }

    private string GiphyQueryBuilder(string baseUrl, string? search)
    {
        var path = baseUrl;
        var queryParams = new Dictionary<string, string>
        {
            {"api_key", _apiKey },
            {"rating", "g"}
        };
        
        queryParams.Add("limit", "25");
        queryParams.Add("offset", "0");
        
        if (!string.IsNullOrWhiteSpace(search) && search.Length > 0)
        {
            path += "search";
            queryParams.Add("q", search);
        }
        else
        {
            path += "trending";
        }

        return QueryHelpers.AddQueryString(path, queryParams);
    }
}