namespace nexus_flow.Entities;

public class WarehouseStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public int AvailableQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public uint RowVersion { get; set; }
}