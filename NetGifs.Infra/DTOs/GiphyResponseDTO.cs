using System.Text.Json.Serialization;

namespace NetGifs.Infra.DTOs;

public class GiphyResponseDTO
{
    [JsonPropertyName("data")]
    public List<DataDTO> Data { get; set; } = [];
    
    [JsonPropertyName("meta")]
    public MetaDTO Meta { get; set; }
    
    [JsonPropertyName("pagination")]
    public PaginantionDTO Pagination { get; set; }
}

public class PaginantionDTO
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }
    
    [JsonPropertyName("count")]
    public int Count { get; set; }
    
    [JsonPropertyName("offset")]
    public int Offset { get; set; }
}

public class MetaDTO
{
    [JsonPropertyName("status")]
    public int Status { get; set; }
    
    [JsonPropertyName("msg")]
    public string Msg { get; set; } = string.Empty;
    
    [JsonPropertyName("response_id")]
    public string ResponseId { get; set; } = string.Empty;
}

public class DataDTO
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("images")]
    public ImagesDTO Images { get; set; }
    
}

public class ImagesDTO
{
    [JsonPropertyName("original")]
    public OriginalDTO Original { get; set; }
    
    [JsonPropertyName("fixed_height")]
    public FixedHeightDTO FixedHeight { get; set; }
    
    [JsonPropertyName("downsized")]
    public DownsizedtDTO Downsized { get; set; }
    
    [JsonPropertyName("fixed_width")]
    public FixedWidthDTO FixedWidth { get; set; }
}

public class OriginalDTO
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("webp")]
    public string WebP { get; set; } = string.Empty;
}

public class FixedHeightDTO
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("webp")]
    public string WebP { get; set; } = string.Empty;
}

public class FixedWidthDTO
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("webp")]
    public string WebP { get; set; } = string.Empty;
}
public class DownsizedtDTO
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("webp")]
    public string WebP { get; set; } = string.Empty;
}

