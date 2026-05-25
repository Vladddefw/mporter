namespace EntityFramework.Models;

public class Product
{
    public Product(string? title, string? description, string? category, decimal price, int apiId)
    {
        ApiId = apiId;
        Title = title;
        Description = description;
        Category = category;
        Price = price;
    }

    public Guid Id { get; set; }

    public int ApiId { get; private set; }

    public string? Title { get; private set; }

    public string? Description { get; private set; }

    public string? Category { get; private set; }

    public decimal Price { get; set; }

    public void Update(
        string? title,
        string? description,
        string? category,
        decimal price)
    {
        Title = title;
        Description = description;
        Category = category;
        Price = price;
    }
}