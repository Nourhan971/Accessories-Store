using Accessories.DTOs.Admin;
using Accessories.Models;

namespace Accessories.Mapprs.Admin
{
    public class OrderItemMapper
    {
        public static OrderItemDTO MapToDTO(OrderItem orderitem)
        {
            return new OrderItemDTO
            {
                Id = orderitem.Id,
                Quantity = orderitem.Quantity,
                Price = orderitem.Price,
                ProductName = orderitem.Product.Name
            };
        }
    }
}
