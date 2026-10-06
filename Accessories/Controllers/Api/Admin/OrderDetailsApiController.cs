using Accessories.Data;
using Accessories.Mapprs.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Api
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrderDetailsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public OrderDetailsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderDetailsById(int id)
        {
            var order = await _context.Order
                .Include(o=>o.OrderItems)
                .ThenInclude(oi=>oi.Product)
                .FirstOrDefaultAsync(o=>o.Id == id);

            if(order == null)
                return NotFound();

            var OrderDetails = OrderDetailsMapper.MapToDTO(order);
            return Ok(OrderDetails);
            
            
        }
    }
}
