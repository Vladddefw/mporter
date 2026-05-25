namespace Application.Products.Requests.Paged;

public record PagedRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}