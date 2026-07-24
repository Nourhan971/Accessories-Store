using Accessories.DTOs;
using Accessories.Models;

namespace Accessories.Mapprs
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
