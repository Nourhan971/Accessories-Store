using Accessories.Data;
using Accessories.DTOs.Admin;
using Accessories.Mapprs;
using Accessories.Mapprs.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.Api.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Product.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Product.FindAsync(id);
            
            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddProductDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var product = ProductMapper.MapToDTO(dto);

            await _context.Product.AddAsync(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                 nameof(GetProductById),
                 new { id = product.Id },
                 product
                 );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDTO dto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _context.Product.FindAsync(id);

            if(product == null)
                return NotFound();

            ProductMapperUpdate.MapToProduct(product, dto);
            await _context.SaveChangesAsync();
            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Product.FindAsync(id);

            if(product == null)
                return NotFound();

            _context.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();

        }

    }
}
