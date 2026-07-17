using Accessories.Data;
using Accessories.Models;
using Microsoft.AspNetCore.Mvc;

namespace Accessories.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        

    }
}
