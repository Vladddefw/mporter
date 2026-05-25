using Application.Products.Responses;
using MediatR;

namespace Application.Products.Queries.GetProductById;

public record GetProductByIdQueryResponse(Guid Id) : IRequest<ProductResponse>;