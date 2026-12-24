namespace nexus_flow.Entities;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // SKU should be unique
    public string Sku { get;set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    
    // Minimum stock for alert
    public int ReorderLevel { get; set; }
    public bool IsDeleted { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}