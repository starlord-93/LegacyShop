using System.Collections.Generic;
using LegacyShop.Models;
using Microsoft.AspNetCore.Mvc;


namespace LegacyShop.Controllers
{
    public class ProductsController : Controller
    {
        private static readonly List<Product> Catalogue = new List<Product>
        {
            new Product { Id = 1, Name = "Keyboard", Price = 1499m },
            new Product { Id = 2, Name = "Mouse",    Price = 799m  },
            new Product { Id = 3, Name = "Monitor",  Price = 12999m }
        };

        public ActionResult Index()
        {
            return View(Catalogue);
        }
    }
}
