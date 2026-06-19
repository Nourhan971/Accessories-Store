using Accessories.Enums;
using Accessories.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accessories.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(o => o.OrderItems)
                .WithOne(o => o.Order)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(o => o.Status)
                .HasDefaultValue(OrderStatus.Pending);

            builder.Property(o => o.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(o => o.CustomerName)
                .IsRequired();

            builder.Property(o => o.CustomerEmail)
                .IsRequired();

            builder.Property(o => o.CustomerPhone)
                .IsRequired();

            builder.Property(o => o.CustomerLocation)
                .IsRequired();
        }
    }
}
