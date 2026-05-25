using Application.Products.Responses;
using EntityFramework.Models;
using EntityFramework.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler 
    (IRepository<Product> productRepository)
    : IRequestHandler<GetProductByIdQueryResponse, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQueryResponse request, CancellationToken cancellationToken)
    { 
        var product =  await productRepository.Table
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        return ProductResponse.MapFromEntity(product);
    }
}