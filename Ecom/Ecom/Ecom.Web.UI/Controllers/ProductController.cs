
using Ecom.Web.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Web.UI.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult List()
        {
            //List<Product> products = new List<Product>();
            //database get all
            //prodcuts = getAllProduct();

            List<Product> products = new List<Product>
            {
            new Product
            {
                Name = "Smartphone X100",
                Image = "x100.jpg",
                Quantity = 50,
                Price = 499.99,
                Description = "Latest smartphone with a 6.5-inch screen and 128GB storage."
            },
            new Product
            {
                Name = "Bluetooth Headphones",
                Image = "headphones.jpg",
                Quantity = 150,
                Price = 79.99,
                Description = "Wireless headphones with noise cancellation feature."
            },
            new Product
            {
                Name = "Laptop Pro 15",
                Image = "laptop.jpg",
                Quantity = 30,
                Price = 1299.99,
                Description = "High-performance laptop with 16GB RAM and 512GB SSD."
            },
            new Product
            {
                Name = "Wireless Mouse",
                Image = "mouse.jpg",
                Quantity = 200,
                Price = 19.99,
                Description = "Ergonomic wireless mouse with 2.4GHz connectivity."
            },
            new Product
            {
                Name = "4K Ultra HD TV",
                Image = "tv.jpg",
                Quantity = 20,
                Price = 799.99,
                Description = "55-inch 4K TV with HDR and smart features."
            },
            new Product
            {
                Name = "Gaming Console X",
                Image = "console.jpg",
                Quantity = 25,
                Price = 349.99,
                Description = "Next-gen gaming console with 1TB storage."
            },
            new Product
            {
                Name = "Smartwatch 2.0",
                Image = "smartwatch.jpg",
                Quantity = 80,
                Price = 199.99,
                Description = "Water-resistant smartwatch with heart rate monitor."
            },
            new Product
            {
                Name = "Portable Speaker",
                Image = "speaker.jpg",
                Quantity = 100,
                Price = 49.99,
                Description = "Compact Bluetooth speaker with high-quality sound."
            },
            new Product
            {
                Name = "Electric Kettle",
                Image = "kettle.jpg",
                Quantity = 120,
                Price = 29.99,
                Description = "1.5L electric kettle with quick boiling function."
            },
            new Product
            {
                Name = "Tablet Pro 8",
                Image = "tablet.jpg",
                Quantity = 75,
                Price = 349.99,
                Description = "8-inch tablet with 64GB storage and high-resolution display."
            }
        };


            return View(products);
        }
        public IActionResult Detail(int id)
        {
            Product product = new Product
            {
                Name = "Electric Kettle",
                Image = "kettle.jpg",
                Quantity = 120,
                Price = 29.99,
                Description = "1.5L electric kettle with quick boiling function."
            };
            //database  get by Id

            return View(product);
        }
    }
}
