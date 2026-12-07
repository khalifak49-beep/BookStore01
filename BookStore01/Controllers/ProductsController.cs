using BookStore01.Data;
using BookStore01.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore01.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Product> products = _context.Products
                .Include(p => p.Category)
                .ToList();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            Product? product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Detail)
                .Include(p => p.Tags)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        public IActionResult Create()
        {
            ViewBag.CategoryList = new SelectList(
                _context.Categories.ToList(), "Id", "Name");
            ViewBag.TagList = _context.Tags.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product, string description, int[] tagIds)
        {
            ProductDetail detail = new ProductDetail();
            detail.Description = description ?? string.Empty;
            product.Detail = detail;

            List<Tag> chosenTags = _context.Tags
                .Where(t => tagIds.Contains(t.Id))
                .ToList();
            product.Tags = chosenTags;

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Product? product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
