namespace Accessories.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Description { get; set; } =string.Empty;
        public string Material { get; set; } = string.Empty;
        public Department Department { get; set; } = null!;
        public int DepartmentId { get; set; }
        public Category Category { get; set; } = null!;
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
