using Accessories.Enums;

namespace Accessories.DTOs.Admin
{
    public class OrderDTO
    {
        public int Id;
        public double TotalPrice { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public ICollection<OrderItemDTO> OrderItemDTO { get; set; } = new List<OrderItemDTO>();

    }
}
