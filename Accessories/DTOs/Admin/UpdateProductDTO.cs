namespace Accessories.DTOs.Admin
{
    public class UpdateProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
