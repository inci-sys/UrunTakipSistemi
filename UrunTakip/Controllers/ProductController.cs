using Microsoft.AspNetCore.Mvc;
using UrunTakip.Data;
using UrunTakip.Models;
using System.Linq;

namespace UrunTakip.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search, string status, int? minQty, int? maxQty)
        {
            var products = _context.Products.AsQueryable();
            
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.Name.Contains(search));
            }

            if (!string.IsNullOrEmpty(status))
            {
               if (!string.IsNullOrEmpty(status))
                {
                    if (status == "OK")
                    {
                        products = products.Where(p => p.Quantity > 20);
                    }
                    else if (status == "LOW")
                    {
                        products = products.Where(p => p.Quantity >= 10 && p.Quantity <= 20);
                    }
                    else if (status == "CRITICAL")
                    {
                        products = products.Where(p => p.Quantity < 10);
                    }
                }
            }

            if (minQty.HasValue)
            {
                products = products.Where(p => p.Quantity >= minQty.Value);
            }

            if (maxQty.HasValue)
            {
                products= products.Where(p => p.Quantity <= maxQty.Value);
            }

            ViewBag.TotalCount = _context.Products.Count();
            ViewBag.CriticalCount = _context.Products.Count(p => p.Quantity < 10);
            ViewBag.LowCount = _context.Products.Count(p => p.Quantity >= 10 && p.Quantity <= 20);
            ViewBag.OkCount = _context.Products.Count(p => p.Quantity > 20);
            
            return View(products.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            var existingProduct = _context.Products
                .FirstOrDefault(p => p.Name == product.Name);

            if (existingProduct != null)
            {
                existingProduct.Quantity += product.Quantity;
            }
            else
            {
                _context.Products.Add(product);
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

                [HttpPost]
                public IActionResult Delete(int id)
                {
                    var product = _context.Products.Find(id);
                    if (product != null)
                    {
                        _context.Products.Remove(product);
                        _context.SaveChanges();
                    }

                    return RedirectToAction("Index");
                }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!ModelState.IsValid) 
                return View(product);

            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}

