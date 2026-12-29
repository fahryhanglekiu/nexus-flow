using Microsoft.EntityFrameworkCore;
using nexus_flow.Data;
using nexus_flow.DTOs.Warehouses;
using nexus_flow.Entities;
using nexus_flow.Exceptions;
using nexus_flow.Services.Interfaces;

namespace nexus_flow.Services;

public class WarehouseService(AppDbContext context) : IWarehouseService
{
    public async Task<WarehouseResponse> CreateAsync(CreateWarehouseRequest request, CancellationToken ct)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var dataExist = await context.Warehouses.AnyAsync(x => x.Code == normalizedCode, ct);

        if (dataExist)
            throw new ConflictException($"Warehouse code '{normalizedCode}' already exists.");

        var warehouse = new Warehouse()
        {
            Name = request.Name.Trim(),
            City = request.City.Trim(),
            Code = normalizedCode
        };

        context.Warehouses.Add(warehouse);
        await context.SaveChangesAsync(ct);

        return BuildWarehouseResponse(warehouse);
    }

    public async Task<List<WarehouseResponse>> GetAllAsync(CancellationToken ct = default)
    {
        return await context.Warehouses.AsNoTracking().OrderBy(x => x.Code).Select(x => new WarehouseResponse
        {
            Id = x.Id,
            Code = x.Code,
            Name = x.Name,
            City = x.City,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt
        }).ToListAsync(ct);
    }

    private static WarehouseResponse BuildWarehouseResponse(Warehouse warehouse)
    {
        return new WarehouseResponse()
        {
            Id = warehouse.Id,
            CreatedAt = warehouse.CreatedAt,
            Name = warehouse.Name,
            Code = warehouse.Code,
            City = warehouse.City,
            IsActive = warehouse.IsActive
        };
    }
}
