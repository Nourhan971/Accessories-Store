using Accessories.DTOs.Customer;
using Accessories.Models;

namespace Accessories.Mapprs.Customer
{
    public class OrderItemMapper
    {
        public static OrderItem MapToOrderItem(OrderItemDTO dto, Product product)
        {
            return new OrderItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
            };
        }
    }
}
