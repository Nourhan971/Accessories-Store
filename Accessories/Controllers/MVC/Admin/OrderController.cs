using Accessories.Data;
using Accessories.Mapprs.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.MVC.Admin
{
    public class OrderController : Controller
    {

        private readonly ApplicationDbContext _context;
        public OrderController(ApplicationDbContext context)
        {
             _context = context;   
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Order
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product).ToListAsync();
            return View("~/Views/Admin/Order/Index.cshtml", orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Order
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var orderDetailsDTO =
                OrderDetailsMapper.MapToDTO(order);

            return View(
                "~/Views/Admin/Order/Details.cshtml",
                orderDetailsDTO
            );
        }
    }
}
