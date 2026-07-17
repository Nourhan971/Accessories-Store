using Accessories.Models;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Data.Seed
{
    public class DepartmentCategorySeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DepartmentCategory>().HasData(
                new DepartmentCategory
                {
                    CategoryId = 1,
                    DepartmentId = 2
                },
                new DepartmentCategory
                {
                    CategoryId = 2,
                    DepartmentId = 1
                },
                new DepartmentCategory
                {
                    CategoryId = 3,
                    DepartmentId = 2
                },
                new DepartmentCategory
                {
                    CategoryId = 4,
                    DepartmentId = 2
                },
                new DepartmentCategory
                {
                    CategoryId = 5,
                    DepartmentId = 1
                },
                new DepartmentCategory
                {
                    CategoryId = 5,
                    DepartmentId = 2
                },
                new DepartmentCategory
                {
                    CategoryId = 6,
                    DepartmentId = 1
                },
                new DepartmentCategory
                {
                    CategoryId = 6,
                    DepartmentId = 2
                }
                );
        }
    }
}
