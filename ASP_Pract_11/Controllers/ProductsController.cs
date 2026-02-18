using ASP_Pract_11.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_Pract_11.Controllers
{
    public class ProductsController : Controller
    {
        public List<Product> products;

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Product product)
        {
            if (ModelState.IsValid)
            {
                product.Id = products.Count > 0 ? products.Max(p => p.Id) + 1 : 1;
                products.Add(product);
                return View(nameof(Index));
            }

            return View(nameof(Index),product);
        }
    }
}
