using Microsoft.EntityFrameworkCore;
using nexus_flow.Data;
using nexus_flow.DTOs.Inventory;
using nexus_flow.Entities;
using nexus_flow.Exceptions;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Services;

public class InventoryService(AppDbContext context) : IInventoryService
{
    public async Task<WarehouseStockResponse> RestockAsync(RestockRequest request, CancellationToken ct = default)
    {
        var warehouse = await context.Warehouses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.WarehouseId, ct);

        if (warehouse == null)
            throw new NotFoundException($"Warehouse with id {request.WarehouseId} is not found");
        if (!warehouse.IsActive)
            throw new BusinessRuleException("Cannot restock an inactive warehouse");

        var product = await context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.ProductId, ct);

        if (product == null)
            throw new NotFoundException($"Product with id {request.ProductId} is not found");

        var stock = await context.WarehouseStocks.FirstOrDefaultAsync(x => x.WarehouseId == request.WarehouseId && x.ProductId == request.ProductId, ct);

        if (stock == null)
        {
            stock = new WarehouseStock { WarehouseId = request.WarehouseId, ProductId = request.ProductId, AvailableQuantity = request.Quantity, ReservedQuantity = 0 };
            context.WarehouseStocks.Add(stock);
        }
        else
            stock.AvailableQuantity += request.Quantity;

        await context.SaveChangesAsync(ct);

        return BuildWarehouseStockResponse(stock, warehouse, product);
    }

    public async Task<List<WarehouseStockResponse>> GetLowStockAsync(CancellationToken ct = default)
    {
        return await context.WarehouseStocks.AsNoTracking()
    .Where(ws => !ws.Product.IsDeleted
              && ws.Warehouse.IsActive
              && ws.AvailableQuantity <= ws.Product.ReorderLevel)
    .OrderBy(ws => ws.AvailableQuantity)
    .Select(ws => new WarehouseStockResponse
    {
        Id = ws.Id,
        WarehouseId = ws.WarehouseId,
        WarehouseCode = ws.Warehouse.Code,
        WarehouseName = ws.Warehouse.Name,
        ProductId = ws.ProductId,
        ProductSku = ws.Product.Sku,
        ProductName = ws.Product.Name,
        AvailableQuantity = ws.AvailableQuantity,
        ReservedQuantity = ws.ReservedQuantity,
        ReorderLevel = ws.Product.ReorderLevel
    })
    .ToListAsync(ct);
    }

    private static WarehouseStockResponse BuildWarehouseStockResponse(
        WarehouseStock stock,
        Warehouse warehouse,
        Product product)
    {
        return new WarehouseStockResponse
        {
            Id = stock.Id,
            WarehouseId = warehouse.Id,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            ProductId = product.Id,
            ProductSku = product.Sku,
            ProductName = product.Name,
            AvailableQuantity = stock.AvailableQuantity,
            ReservedQuantity = stock.ReservedQuantity,
            ReorderLevel = product.ReorderLevel
        };
    }
}
