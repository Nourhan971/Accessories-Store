namespace Accessories.Models
{
    public class DepartmentCategory
    {
        public int DepartmentId { get; set; }
        public int CategoryId { get; set; }
        public Department Department { get; set; } = null!;
        public Category Category { get; set; } = null!;

    }
}
