using EcommerceApp.Data;
using EcommerceApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Products()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            if (product.ImageFile != null &&
                product.ImageFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();

                product.ImageFile.CopyTo(memoryStream);

                product.Image = memoryStream.ToArray();
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Products));
        }


        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            if (product.ImageFile != null &&
                product.ImageFile.Length > 0)
            {
                using var memoryStream = new MemoryStream();

                product.ImageFile.CopyTo(memoryStream);

                product.Image = memoryStream.ToArray();
            }

            
            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction("Products");
        }


        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Products");
        }

        // this feathing the user 

        [HttpGet]
        public IActionResult Users()
        {
            var users = _context.Users
                                .Where(u => u.Role == "User")
                                .ToList();

            return View(users);
        }

        //User Edit
        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        public IActionResult EditUser(User user)
        {
            var existingUser = _context.Users.Find(user.Id);

            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;

            _context.SaveChanges();

            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction("Users");
        }
    }
}

