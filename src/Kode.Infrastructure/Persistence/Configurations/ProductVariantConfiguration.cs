using Kode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kode.Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.HasKey(pv => pv.Id);

        builder.Property(pv => pv.Size)
            .HasConversion<string>()
            .HasMaxLength(10);

        builder.Property(pv => pv.Sku)
            .HasMaxLength(50);

        // Unique constraint: one size per product
        builder.HasIndex(pv => new { pv.ProductId, pv.Size })
            .IsUnique();

        builder.Ignore(pv => pv.IsAvailable);
    }
}
