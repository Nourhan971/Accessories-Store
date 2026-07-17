namespace Accessories.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<DepartmentCategory> DepartmentCategories { get; set; } = new List<DepartmentCategory>();
    }
}
