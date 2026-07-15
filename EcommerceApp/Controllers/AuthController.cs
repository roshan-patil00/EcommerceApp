using EcommerceApp.Data;
using EcommerceApp.DTO;
using EcommerceApp.Models;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        // Register Page
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterDto model)
        {
            User user = new User()
            {
                Name = model.Name,
                Email = model.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = "User"
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // Login Page
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDto model)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == model.Email);

            if (user != null &&
                BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
            {
                string token = _jwtService.GenerateToken(user);

                HttpContext.Session.SetString("JWToken", token);

                HttpContext.Session.SetInt32("UserId", user.Id);

                HttpContext.Session.SetString("UserName", user.Name);

                HttpContext.Session.SetString("Role", user.Role);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "User");
            }

            ViewBag.Message = "Invalid Email or Password";

            return View(model);
        }
        // manual insert pass
        public IActionResult GeneratePassword()
        {
            string password = BCrypt.Net.BCrypt.HashPassword("123456");

            return Content(password);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Auth");
        }
    }
}
