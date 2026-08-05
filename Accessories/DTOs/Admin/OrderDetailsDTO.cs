using Accessories.Enums;
using Accessories.Models;

namespace Accessories.DTOs.Admin
{
    public class OrderDetailsDTO
    {
        public int Id { get; set; }
        public double TotalPrice { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerLocation { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public ICollection<OrderItemDTO> OrderItemDTOs { get; set; } = new List<OrderItemDTO>();
    }
}
