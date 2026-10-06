using Accessories.Data;
using Accessories.DTOs.Admin;
using Accessories.Mapprs.Admin;
using Accessories.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Accessories.Controllers.MVC.Admin
{
    [Authorize(Roles = "Admin")]

    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Product.ToListAsync();
            return View("~/Views/Admin/Product/Index.cshtml", products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {

            var departments = await _context.Department.ToListAsync();
            var categories = await _context.Category.ToListAsync();

            ViewBag.Departments = departments;
            ViewBag.Categories = categories;

            return View("~/Views/Admin/Product/Create.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddProductDTO dto)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var message in error.Value.Errors)
                    {
                        Console.WriteLine(
                            $"FIELD: {error.Key} | ERROR: {message.ErrorMessage}"
                        );
                    }
                }

                var departments = await _context.Department.ToListAsync();
                var categories = await _context.Category.ToListAsync();

                ViewBag.Departments = departments;
                ViewBag.Categories = categories;

                return View("~/Views/Admin/Product/Create.cshtml", dto);
            }
            var product = ProductMapper.MapToDTO(dto);

            _context.Product.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            var dto = new UpdateProductDTO
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                Material = product.Material,
                ImageUrl = product.ImageUrl,
                DepartmentId = product.DepartmentId,
                CategoryId = product.CategoryId
            };

            ViewBag.Departments = await _context.Department.ToListAsync();
            ViewBag.Categories = await _context.Category.ToListAsync();

            return View("~/Views/Admin/Product/Edit.cshtml", dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateProductDTO dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await _context.Department.ToListAsync();
                ViewBag.Categories = await _context.Category.ToListAsync();

                return View("~/Views/Admin/Product/Edit.cshtml", dto);
            }

            var product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Description = dto.Description;
            product.Material = dto.Material;
            product.ImageUrl = dto.ImageUrl;
            product.DepartmentId = dto.DepartmentId;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            return View("~/Views/Admin/Product/Delete.cshtml", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Product.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Product.Remove(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
