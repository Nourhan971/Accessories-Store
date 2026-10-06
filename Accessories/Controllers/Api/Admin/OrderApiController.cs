using Accessories.Data;
using Accessories.DTOs.Admin;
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
    public class OrderApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public OrderApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Order.ToListAsync();
            var ordersDTO = orders.Select(OrderMapper.MapToDTO).ToList();
            return Ok(ordersDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderStatus (int id, [FromBody] UpdateStatusDTO dto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = await _context.Order.FindAsync(id);

            if (order == null)
                return NotFound();

            UpdateStatusMapper.MapToOrderStatus(order, dto);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
