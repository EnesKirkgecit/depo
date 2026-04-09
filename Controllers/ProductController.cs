using Microsoft.AspNetCore.Mvc;
using DepoApp.Data;
using DepoApp.Models;
using System.Linq;

namespace DepoApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // 📋 Liste + 🔍 Arama
        public IActionResult Index(string search)
        {
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                products = products.Where(p =>
                    (p.Ad != null && p.Ad.ToLower().Contains(search)) ||
                    (p.Tur != null && p.Tur.ToLower().Contains(search)) ||
                    (p.Renk != null && p.Renk.ToLower().Contains(search))
                );
            }

            return View(products.ToList());
        }

        // ➕ Create (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ➕ Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product p)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(p);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(p);
        }

        // ✏️ Edit (GET)
        public IActionResult Edit(int id)
        {
            var p = _context.Products.Find(id);

            if (p == null)
                return NotFound();

            return View(p);
        }

        // ✏️ Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product p)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(p);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(p);
        }

        // ❌ Delete
        public IActionResult Delete(int id)
        {
            var p = _context.Products.Find(id);

            if (p == null)
                return NotFound();

            _context.Products.Remove(p);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}