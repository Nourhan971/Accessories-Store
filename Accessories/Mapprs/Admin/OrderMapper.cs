using Accessories.DTOs.Admin;
using Accessories.Models;

namespace Accessories.Mapprs.Admin
{
    public class OrderMapper
    {
        public static OrderDTO MapToDTO(Order order)
        {
            return new OrderDTO
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
            };
        }
    }
}
