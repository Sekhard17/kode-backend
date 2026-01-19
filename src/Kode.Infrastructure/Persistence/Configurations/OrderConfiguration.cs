using Kode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kode.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(o => o.OrderNumber)
            .IsUnique();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Subtotal)
            .HasPrecision(18, 2);

        builder.Property(o => o.ShippingCost)
            .HasPrecision(18, 2);

        builder.Property(o => o.Total)
            .HasPrecision(18, 2);

        builder.Property(o => o.ShippingName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.ShippingAddress)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.ShippingCity)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.ShippingRegion)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.ShippingPostalCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(o => o.ShippingPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.ShippingNotes)
            .HasMaxLength(500);

        builder.Property(o => o.TrackingNumber)
            .HasMaxLength(100);

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
