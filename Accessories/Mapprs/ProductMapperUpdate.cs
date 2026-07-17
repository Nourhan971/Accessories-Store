using Accessories.DTOs;
using Accessories.Models;

namespace Accessories.Mapprs
{
    public class ProductMapperUpdate
    {
        public static void MapToProduct (Product product, UpdateProductDTO dto)
        {
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Description = dto.Description;
            product.Material = dto.Material;
            product.DepartmentId = dto.DepartmentId;
            product.CategoryId = dto.CategoryId;
        }
    }
}
