using Accessories.Models;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Data.Seed
{
    public class CategorySeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Rings"
                },
                new Category
                {
                    Id =2,
                    Name = "Peircings"
                },
                new Category
                {
                    Id =3,
                    Name = "Earrings"
                },
                new Category
                {
                    Id =4,
                    Name ="Necklaces"
                },
                new Category
                {
                    Id = 5,
                    Name = "Bracelets"
                },
                new Category
                {
                    Id = 6,
                    Name = "Watches"
                });
        }
    }
}
