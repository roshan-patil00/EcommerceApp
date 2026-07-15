using EcommerceApp.Data;
using EcommerceApp.Models;
using EcommerceApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var products = _context.Products.ToList();

            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int productId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var product = _context.Products.Find(productId);

            if (product == null)
            {
                return NotFound();
            }

            var existingCartItem = _context.Carts
                .FirstOrDefault(c =>
                    c.UserId == userId.Value &&
                    c.ProductId == productId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += 1;
            }
            else
            {
                var cart = new Cart
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    Quantity = 1
                };

                _context.Carts.Add(cart);
            }

            _context.SaveChanges();

            TempData["Success"] = "Product added to cart successfully.";

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Cart()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var cartItems = (
                from cart in _context.Carts
                join product in _context.Products
                    on cart.ProductId equals product.Id
                where cart.UserId == userId.Value
                select new CartItemViewModel
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Image = product.Image,
                    Quantity = cart.Quantity,
                    TotalPrice = product.Price * cart.Quantity
                }
            ).ToList();

            return View(cartItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(int cartId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var cartItem = _context.Carts.FirstOrDefault(c =>
                c.Id == cartId &&
                c.UserId == userId.Value);

            if (cartItem == null)
            {
                return NotFound();
            }

            _context.Carts.Remove(cartItem);
            _context.SaveChanges();

            TempData["Success"] = "Product removed from cart.";

            return RedirectToAction("Cart");
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToWishlist(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var product = _context.Products.Find(productId);

            if (product == null)
            {
                return NotFound();
            }

            var existingWishlistItem = _context.Wishlists
                .FirstOrDefault(w =>
                    w.UserId == userId.Value &&
                    w.ProductId == productId);

            if (existingWishlistItem != null)
            {
                TempData["Info"] =
                    "Product is already in your wishlist.";

                return RedirectToAction(nameof(Index));
            }

            var wishlist = new Wishlist
            {
                UserId = userId.Value,
                ProductId = productId
            };

            _context.Wishlists.Add(wishlist);
            _context.SaveChanges();

            TempData["Success"] =
                "Product added to wishlist successfully.";

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Wishlist()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var wishlistItems =
                (from wishlist in _context.Wishlists
                 join product in _context.Products
                     on wishlist.ProductId equals product.Id
                 where wishlist.UserId == userId.Value
                 select new WishlistItemViewModel
                 {
                     WishlistId = wishlist.Id,
                     ProductId = product.Id,
                     ProductName = product.ProductName,
                     Description = product.Description,
                     Price = product.Price,
                     Image = product.Image
                 }).ToList();

            return View(wishlistItems);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromWishlist(int wishlistId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var wishlistItem = _context.Wishlists
                .FirstOrDefault(w =>
                    w.Id == wishlistId &&
                    w.UserId == userId.Value);

            if (wishlistItem == null)
            {
                return NotFound();
            }

            _context.Wishlists.Remove(wishlistItem);
            _context.SaveChanges();

            TempData["Success"] =
                "Product removed from wishlist.";

            return RedirectToAction(nameof(Wishlist));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BuyNow(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var product = _context.Products.Find(productId);

            if (product == null)
            {
                return NotFound();
            }

            var order = new Order
            {
                UserId = userId.Value,
                ProductId = product.Id,
                Quantity = 1,
                TotalPrice = product.Price,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            TempData["Success"] = "Order placed successfully.";

            return RedirectToAction(nameof(MyOrders));
           
        }


        [HttpGet]
        public IActionResult MyOrders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var orders =
                (from order in _context.Orders
                 join product in _context.Products
                     on order.ProductId equals product.Id
                 where order.UserId == userId.Value
                 orderby order.OrderDate descending
                 select new OrderItemViewModel
                 {
                     OrderId = order.Id,
                     ProductName = product.ProductName,
                     Image = product.Image,
                     Quantity = order.Quantity,
                     TotalPrice = order.TotalPrice,
                     OrderDate = order.OrderDate,
                     Status = order.Status
                 }).ToList();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BuyCart()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var cartItems = _context.Carts
                .Where(c => c.UserId == userId.Value)
                .ToList();

            if (!cartItems.Any())
            {
                TempData["Info"] = "Your cart is empty.";

                return RedirectToAction(nameof(Cart));
            }

            foreach (var cartItem in cartItems)
            {
                var product = _context.Products.Find(cartItem.ProductId);

                if (product == null)
                {
                    continue;
                }

                var order = new Order
                {
                    UserId = userId.Value,
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    TotalPrice = product.Price * cartItem.Quantity,
                    OrderDate = DateTime.Now,
                    Status = "Pending"
                };

                _context.Orders.Add(order);
            }

            // Clear cart after order is placed
            _context.Carts.RemoveRange(cartItems);

            _context.SaveChanges();

            TempData["Success"] = "Your order was placed successfully.";

            return RedirectToAction(nameof(MyOrders));
        }
    }
}
