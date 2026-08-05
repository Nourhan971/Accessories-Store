using Accessories.Data;
using Accessories.Mapprs.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public DepartmentApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departments = await _context.Department.ToListAsync();
            var departmentdto = departments.Select(DepartmentMapper.MapToDTO).ToList();
            return Ok(departmentdto);
        }

        [HttpGet("department/{departmentid}/category")]
        public async Task<IActionResult> GetCategoriesByDepartmentId(int departmentid)
        {
            var categries = await _context.DepartmentCategory
                .Where(dc => dc.DepartmentId == departmentid)
                .Include(dc => dc.Category)
                .Select(dc => CategoryMapper.MapToDTO(dc.Category))
                .ToListAsync();
            return Ok(categries);
        }

    }
}
