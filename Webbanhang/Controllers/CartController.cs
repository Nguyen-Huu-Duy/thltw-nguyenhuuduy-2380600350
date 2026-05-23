using Microsoft.AspNetCore.Mvc;
using Webbanhang.Models;
using Webbanhang.Repositories;
using Webbanhang.Extensions;

namespace Webbanhang.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;
        private const string CART_KEY = "ShoppingCart";

        public CartController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            ViewBag.GrandTotal = cart.Sum(item => item.TotalPrice);
            return View(cart);
        }

        // Thêm vào giỏ
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return NotFound();

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(c => c.Product.Id == id);

            if (cartItem == null)
            {
                cart.Add(new CartItem { Product = product, Quantity = quantity });
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        // Xóa khỏi giỏ
        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var cartItem = cart.FirstOrDefault(c => c.Product.Id == id);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
            }

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        // Trang Checkout
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any()) return RedirectToAction("Index", "Product");

            var order = new Order
            {
                TotalOrderAmount = cart.Sum(item => item.TotalPrice)
            };
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("ShoppingCart") ?? new List<CartItem>();

            // Kiểm tra giỏ hàng trống
            if (!cart.Any()) return RedirectToAction("Index", "Product");

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalOrderAmount = cart.Sum(item => item.TotalPrice);

                order.OrderItems = cart.Select(c => new OrderDetail
                {
                    ProductId = c.Product.Id,
                    Quantity = c.Quantity,
                    Price = c.Product.Price
                }).ToList();

                // [CODE LƯU DB Ở ĐÂY]

                HttpContext.Session.Remove("ShoppingCart");
                return View("OrderSuccess", order);
            }

            // Đảm bảo dữ liệu được gán lại nếu model không hợp lệ
            order.OrderItems = cart.Select(c => new OrderDetail
            {
                ProductId = c.Product.Id,
                Quantity = c.Quantity,
                Price = c.Product.Price
            }).ToList();

            // FIX CS0161: Luôn trả về view nếu không rơi vào các trường hợp trên
            return View(order);
        }
    }
}