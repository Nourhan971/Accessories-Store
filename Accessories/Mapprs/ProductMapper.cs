using Accessories.DTOs;
using Accessories.Models;

namespace Accessories.Mapprs
{
    public class ProductMapper
    {
        public static Product MapToProduct (AddProductDTO dto)
        {
            return new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                Material = dto.Material,
                DepartmentId = dto.DepartmentId,
                CategoryId = dto.CategoryId
            };
        }
    }
}
