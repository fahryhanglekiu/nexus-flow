using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nexus_flow.Entities;

namespace nexus_flow.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // set primary key
        builder.HasKey(x => x.Id);
        
        builder.HasIndex(x => x.Email).IsUnique();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Users_CreditBalance", "\"CreditBalance\" >= 0");
        });

        builder.Property(x => x.CreditBalance).HasPrecision(18, 2);
        builder.Property(x => x.Role).HasConversion<string>();
    }
}