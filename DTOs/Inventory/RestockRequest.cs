namespace nexus_flow.DTOs.Inventory;

public record RestockRequest
{
    public Guid WarehouseId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
