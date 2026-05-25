using Application.Products.Queries.GetPagedProducts;
using Application.Products.Queries.GetProductById;
using Application.Products.Responses;
using Application.Products.Responses.Paged;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken ct)
    {
        var response = await mediator.Send(new GetProductByIdQueryResponse(id), ct);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProductResponse>>> GetAll([FromQuery] GetPagedProductsQuery request, CancellationToken ct)
    {
        return Ok(await mediator.Send(request, ct));
    }
}