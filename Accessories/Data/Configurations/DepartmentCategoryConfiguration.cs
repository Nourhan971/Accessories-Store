using Accessories.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accessories.Data.Configurations
{
    public class DepartmentCategoryConfiguration : IEntityTypeConfiguration<DepartmentCategory>
    {
        public void Configure(EntityTypeBuilder<DepartmentCategory> builder)
        {
            builder.HasOne(dc => dc.Department)
                .WithMany(d => d.DepartmentCategories)
                .OnDelete(DeleteBehavior.Restrict)
                .HasForeignKey(dc => dc.DepartmentId);

            builder.HasOne(dc => dc.Category)
                .WithMany(c => c.DepartmentCategories)
                .OnDelete(DeleteBehavior.Restrict)
                .HasForeignKey(dc => dc.CategoryId);

            builder.HasKey(dc => new
            {
                dc.DepartmentId,dc.CategoryId
            });
        }
    }
}
