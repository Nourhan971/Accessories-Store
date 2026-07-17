using Accessories.Models;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Data.Seed
{
    public class DepartmentSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "Men"
                },
                new Department
                {
                    Id = 2,
                    Name = "Women"
                });
        }
    }
}
