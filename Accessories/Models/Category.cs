namespace Accessories.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
