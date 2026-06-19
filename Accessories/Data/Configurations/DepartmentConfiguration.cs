using Accessories.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accessories.Data.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasMany(d => d.Products)
                .WithOne(p => p.Department);

            builder.HasMany(d => d.Categories)
                .WithOne(c => c.Department)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(d => d.Name)
                .IsRequired();
        }
    }
}
