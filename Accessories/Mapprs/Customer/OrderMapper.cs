using Accessories.DTOs.Customer;
using Accessories.Enums;
using Accessories.Models;

namespace Accessories.Mapprs.Customer
{
    public class OrderMapper
    {
        public static Order MapToOrder(OrderDTO dto)
        {
            return new Order
            {
                CustomerName = dto.CustomerName,
                CustomerLocation = dto.CustomerLocation,
                CustomerPhone = dto.CustomerPhone,
                CustomerEmail = dto.CustomerEmail,
                CreatedAt = DateTime.UtcNow,
                Status = OrderStatus.Pending
            };
        }
    }

}
