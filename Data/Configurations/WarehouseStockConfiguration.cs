using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nexus_flow.Entities;

namespace nexus_flow.Data.Configurations;

public class WarehouseStockConfiguration : IEntityTypeConfiguration<WarehouseStock>
{
    public void Configure(EntityTypeBuilder<WarehouseStock> builder)
    {
        builder.HasKey(ws => ws.Id);
        
        builder.HasIndex(ws => new {ws.WarehouseId, ws.ProductId}).IsUnique();
        builder.Property(ws => ws.RowVersion).IsRowVersion();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_WarehouseStocks_AvailableQuantity", "\"AvailableQuantity\" >= 0");
            t.HasCheckConstraint("CK_WarehouseStocks_ReservedQuantity", "\"ReservedQuantity\" >= 0");
        });

        builder.HasOne(ws => ws.Warehouse).WithMany().HasForeignKey(ws => ws.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ws => ws.Product).WithMany().HasForeignKey(ws => ws.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}