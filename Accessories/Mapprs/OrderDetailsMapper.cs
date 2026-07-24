using Accessories.DTOs;
using Accessories.Models;

namespace Accessories.Mapprs
{
    public class OrderDetailsMapper
    {
        public static OrderDetailsDTO MapToDTO(Order order)
        {
            return new OrderDetailsDTO
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                CustomerName = order.CustomerName,
                CustomerLocation = order.CustomerLocation,
                CustomerEmail = order.CustomerEmail,
                CustomerPhone = order.CustomerPhone,
                CreatedAt = order.CreatedAt,
                OrderItemDTOs = order.OrderItems.Select(OrderItemMapper.MapToDTO).ToList(),
            };
        }
    }
}
