using Accessories.DTOs.Customer;
using Accessories.Models;

namespace Accessories.Mapprs.Customer
{
    public class DepartmentMapper
    {
        public static DepartmentDTO MapToDTO(Department department)
        {
            return new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
            };
        }
    }
}
