using System.Text.Json.Serialization;

namespace SharedLib.Dtos;

public class ProductImportDto : ImportEntityDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("price")] public decimal Price { get; set; }
}

public class ProductsImportResponse
{
    [JsonPropertyName("products")]
    public List<ProductImportDto>? Products { get; set; }
}