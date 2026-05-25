using EntityFramework.Models;

namespace Application.Products.Responses;

public class ProductResponse
{
    public Guid Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    public decimal Price { get; set; }

    public static ProductResponse? MapFromEntity(Product? entity)
    {
        return entity == null ? null : new ProductResponse
        {
            Id = entity.Id,
            Price = entity.Price,
            Title = entity.Title,
            Description = entity.Description,
            Category = entity.Category,
        };
    }
}