using Accessories.Data;
using Microsoft.AspNetCore.Mvc;

namespace Accessories.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context)
        {
            _context = context;
        }

       
    }
}
