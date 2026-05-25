using Application.Products.Requests.Paged;
using Application.Products.Responses;
using Application.Products.Responses.Paged;
using MediatR;

namespace Application.Products.Queries.GetPagedProducts;

public record GetPagedProductsQuery : PagedRequest, IRequest<PagedResponse<ProductResponse>>
{
    public string? Category { get; set; }
    public string? Search { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}