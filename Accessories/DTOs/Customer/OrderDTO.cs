using Accessories.Models;

namespace Accessories.DTOs.Customer
{
    public class OrderDTO
    {  
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerLocation { get; set; } = string.Empty;
        public ICollection<OrderItemDTO> OrderItemsDTO { get; set; } = new List<OrderItemDTO>();
    }
}
