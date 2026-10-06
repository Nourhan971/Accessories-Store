using Accessories.DTOs.Admin;
using Accessories.Models;

namespace Accessories.Mapprs.Admin
{
    public class ProductMapper
    {
        public static Product MapToDTO (AddProductDTO dto)
        {
            return new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                Material = dto.Material,
                DepartmentId = dto.DepartmentId,
                CategoryId = dto.CategoryId,
                ImageUrl = dto.ImageUrl
            };
        }
    }
}
