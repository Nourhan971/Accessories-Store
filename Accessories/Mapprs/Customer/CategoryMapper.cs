using Accessories.DTOs.Customer;
using Accessories.Models;

namespace Accessories.Mapprs.Customer
{
    public class CategoryMapper
    {
        public static CategoryDTO MapToDTO(Category category)
        {
            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name
            };
        }
    }
}
