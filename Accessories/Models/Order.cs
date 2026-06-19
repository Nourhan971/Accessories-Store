using Accessories.Enums;
namespace Accessories.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public double TotalPrice { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerLocation { get; set; } = string.Empty ;
        public int CustomerPhone { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } 
        public OrderStatus Status { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
