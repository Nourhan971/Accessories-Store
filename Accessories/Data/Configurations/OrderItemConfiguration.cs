using Accessories.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accessories.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasOne(o => o.Product)
                .WithMany(p => p.OrderItems)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(o => o.Quantity)
                .HasDefaultValue(1);
        }
    }
}
