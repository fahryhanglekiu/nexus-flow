using nexus_flow.DTOs.Inventory;

namespace nexus_flow.Services.Interfaces;

public interface IInventoryService
{
    Task<WarehouseStockResponse> RestockAsync(RestockRequest request, CancellationToken ct = default);
    Task<List<WarehouseStockResponse>> GetLowStockAsync(CancellationToken ct = default);
}
