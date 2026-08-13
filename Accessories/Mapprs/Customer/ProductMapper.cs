using Accessories.DTOs.Customer;
using Accessories.Models;

namespace Accessories.Mapprs.Customer
{
    public class ProductMapper
    {
        public static ProductDTO MapToDTO(Product product)
        {
            return new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
            };
        }
    }
}
