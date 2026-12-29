using Microsoft.EntityFrameworkCore;
using nexus_flow.Data;
using nexus_flow.DTOs.Products;
using nexus_flow.Entities;
using nexus_flow.Exceptions;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Services;

public class ProductService(AppDbContext context) : IProductService
{
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();

        var skuExist = await context.Products.IgnoreQueryFilters().AnyAsync(x => x.Sku == normalizedSku, ct);

        if (skuExist)
            throw new ConflictException($"Product SKU '{normalizedSku}' already exists.");

        var product = new Product()
        {
            Sku = normalizedSku,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            UnitPrice = request.UnitPrice,
            ReorderLevel = request.ReorderLevel
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(ct);

        return BuildProductResponse(product);
    }

    public async Task<List<ProductResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Products.AsNoTracking().OrderBy(x => x.Name).Select(x => new ProductResponse
        {
            Id = x.Id,
            Sku = x.Sku,
            Name = x.Name,
            Description = x.Description,
            UnitPrice = x.UnitPrice,
            ReorderLevel = x.ReorderLevel,
            CreatedAt = x.CreatedAt
        }).ToListAsync(ct);
    }

    public async Task SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(x => x.Id == id, ct);

        if (product == null)
            throw new NotFoundException($"Product with Id {id} not found");

        product.IsDeleted = true;

        await context.SaveChangesAsync(ct);
    }

    private static ProductResponse BuildProductResponse(Product product)
    {
        return new ProductResponse()
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            Description = product.Description,
            UnitPrice = product.UnitPrice,
            ReorderLevel = product.ReorderLevel,
            CreatedAt = product.CreatedAt
        };
    }
}
