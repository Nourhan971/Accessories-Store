namespace Accessories.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<DepartmentCategory> DepartmentCategories { get; set; } = new List<DepartmentCategory>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
