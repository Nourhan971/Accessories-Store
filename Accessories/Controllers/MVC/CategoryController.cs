using Accessories.Data;
using Microsoft.AspNetCore.Mvc;

namespace Accessories.Controllers.MVC
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CategoryController(ApplicationDbContext context)
        {
                _context = context;
        }
       
    }
}
