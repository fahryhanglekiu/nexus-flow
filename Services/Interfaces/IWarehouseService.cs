using nexus_flow.DTOs.Warehouses;

namespace nexus_flow.Services.Interfaces;

public interface IWarehouseService
{
    Task<WarehouseResponse> CreateAsync(CreateWarehouseRequest request, CancellationToken ct = default);
    Task<List<WarehouseResponse>> GetAllAsync(CancellationToken ct);
}
