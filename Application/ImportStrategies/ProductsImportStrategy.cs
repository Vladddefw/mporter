using System.Text.Json;
using EntityFramework.Models;
using EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using SharedLib.Dtos;

namespace Application.ImportStrategies;

public class ProductsImportStrategy(IRepository<Product> productRepository) : IImportStrategy<ProductImportDto>
{
    public string Name => "Products";
    public string Url => "https://dummyjson.com/products";

    public List<ProductImportDto> DeseSerializeToDto(string json)
    {
        var products = JsonSerializer.Deserialize<ProductsImportResponse>(json);
        return products?.Products ?? new List<ProductImportDto>();
    }

    public async Task SyncEntities(List<ProductImportDto> productImportDtos)
    {
        var productImportDtoIds = productImportDtos.Select(x => x.Id).ToList();

        var productToUpdate = await productRepository.Table
            .Where(x => productImportDtoIds.Contains(x.ApiId))
            .ToListAsync();

        if (productToUpdate.Count == 0)
        {
            productRepository.Table.AddRange(MapToEntities(productImportDtos));
        }
        else
        {
            var productImportDtoDictionary = productImportDtos
                .ToDictionary(x => x.Id, x => x);

            foreach (var product in productToUpdate)
            {
                productImportDtoDictionary.TryGetValue(product.ApiId, out var productImportDto);

                if (productImportDto == null)
                    continue;

                product.Update(
                    title: productImportDto.Title,
                    description: productImportDto.Description,
                    category: productImportDto.Category,
                    price: productImportDto.Price);
            }
        }

        await productRepository.SaveChangesAsync();
    }

    private List<Product> MapToEntities(List<ProductImportDto> productImportDtos)
    {
        return productImportDtos.Select(x => 
            new Product(
                apiId: x.Id, 
                title: x.Title, 
                description: x.Description, 
                category: x.Category, 
                price: x.Price)
        ).ToList();
    }
}