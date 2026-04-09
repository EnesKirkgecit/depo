using Microsoft.AspNetCore.Mvc;
using DepoApp.Data;
using DepoApp.Models;
using System.Linq;

namespace DepoApp.Controllers.Api
{
    [Route("api/ProductApi")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductApiController(AppDbContext context)
        {
            _context = context;
        }

        // 📋 GET ALL + SEARCH (TEK METOD)
        [HttpGet]
        public IActionResult GetAll(string? search)
        {
            var data = _context.Products.ToList();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(p =>
                    p.Ad.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Tur.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Renk.Contains(search, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return Ok(data);
        }

        // 🔍 GET BY ID
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            return Ok(product);
        }

        // ➕ CREATE
        [HttpPost]
        public IActionResult Create(Product p)
        {
            _context.Products.Add(p);
            _context.SaveChanges();
            return Ok(p);
        }

        // ✏️ UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product p)
        {
            var existing = _context.Products.Find(id);
            if (existing == null) return NotFound();

            existing.Ad = p.Ad;
            existing.Tur = p.Tur;
            existing.Adet = p.Adet;
            existing.Agirlik = p.Agirlik;
            existing.Renk = p.Renk;

            _context.SaveChanges();
            return Ok(existing);
        }

        // ❌ DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var p = _context.Products.Find(id);
            if (p == null) return NotFound();

            _context.Products.Remove(p);
            _context.SaveChanges();

            return Ok();
        }
    }
}