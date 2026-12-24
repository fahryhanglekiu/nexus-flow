namespace nexus_flow.Entities;

public class WarehouseStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WarehouseId { get; set; }
    public int AvailableQuantity { get; set; }
    public int ReservedQuantity { get; set; }
    public uint RowVersion { get; set; }
}