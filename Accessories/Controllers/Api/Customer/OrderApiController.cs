using Accessories.Data;
using Accessories.DTOs.Customer;
using Accessories.Mapprs.Customer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.Api.Customer
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public OrderApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder (OrderDTO dto)
        {
            if(dto.OrderItemsDTO == null || dto.OrderItemsDTO.Count ==0)
            {
                return BadRequest("Order must contain at least one product.");
            }

            var productIds = dto.OrderItemsDTO
                .Select(orderItems => orderItems.ProductId).Distinct().ToList();

            var products = await _context.Product
                .Where(p => productIds.Contains(p.Id)).ToListAsync();

            var order = OrderMapper.MapToOrder(dto);

            foreach(var item in dto.OrderItemsDTO)
            {
                var product = products.First(p => p.Id == item.ProductId);

                order.TotalPrice += product.Price * item.Quantity;

                var orderItem = OrderItemMapper.MapToOrderItem(item, product);

                order.OrderItems.Add(orderItem);
            }
             
            _context.Order.Add(order);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                order.Id,
                order.TotalPrice,
                order.Status
            });
        }

    }
}
