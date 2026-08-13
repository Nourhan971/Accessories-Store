using Accessories.Data;
using Accessories.Mapprs.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductApiController(ApplicationDbContext conext)
        {
            _context = conext;
        }

        [HttpGet("departments/{departmentId}/categories/{categoryId}/products")]
        public async Task<IActionResult> GetAllProductsByDepartmentIdAndCategoryId(int departmentId, int categoryId)
        {
            var products = await _context.Product
                .Where(p => p.DepartmentId == departmentId && p.CategoryId == categoryId)
                .Select(p => ProductMapper.MapToDTO(p))
                .ToListAsync();

            return Ok(products);
        }

    }
}
