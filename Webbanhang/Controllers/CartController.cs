using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Webbanhang.Models;

namespace Webbanhang.Controllers
{
    [Authorize] // Ép buộc người dùng đăng nhập mới được thao tác với Giỏ hàng & Đặt cọc
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hàm lấy Id của User đang đăng nhập trong hệ thống Identity chuẩn chỉnh
        private string GetCartUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // 1. Hiển thị giỏ hàng từ Database thật
        public IActionResult Index()
        {
            string userId = GetCartUserId();

            // Lấy danh sách sản phẩm trong giỏ hàng ra kèm theo dữ liệu Product liên kết
            var cartItems = _context.CartItems
                                    .Include(c => c.Product)
                                    .Where(c => c.UserId == userId)
                                    .ToList();

            ViewBag.GrandTotal = cartItems.Sum(item => item.TotalPrice);
            return View(cartItems);
        }

        // 2. Thêm sản phẩm vào giỏ hàng thật trong Database
        public IActionResult AddToCart(int id, int quantity = 1)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            string userId = GetCartUserId();

            // Tìm xem chiếc xe này đã có trong giỏ hàng của người dùng này chưa
            var cartItem = _context.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == id);

            if (cartItem == null)
            {
                // Nếu chưa có, tạo mới một dòng trong bảng CartItems
                cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = id,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                // Nếu có rồi, cộng dồn số lượng
                cartItem.Quantity += quantity;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // 3. Xóa sản phẩm khỏi giỏ hàng thật trong Database
        public IActionResult RemoveFromCart(int id)
        {
            string userId = GetCartUserId();

            // Tìm sản phẩm dựa trên ProductId và UserId để đảm bảo xóa đúng giỏ hàng
            var cartItem = _context.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == id);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // 4. Trang Checkout (Hiển thị form lập hợp đồng)
        public IActionResult Checkout()
        {
            string userId = GetCartUserId();
            var cartItems = _context.CartItems.Include(c => c.Product).Where(c => c.UserId == userId).ToList();

            if (!cartItems.Any()) return RedirectToAction("Index", "Product");

            var order = new Order
            {
                TotalOrderAmount = cartItems.Sum(item => item.TotalPrice)
            };
            return View(order);
        }

        // 5. Xử lý lưu Hóa đơn & Chi tiết Đơn hàng vào Database thật khi bấm đặt mua
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            string userId = GetCartUserId();

            // Lấy lại giỏ hàng thật từ database ra
            var cartItems = _context.CartItems.Include(c => c.Product).Where(c => c.UserId == userId).ToList();

            if (!cartItems.Any()) return RedirectToAction("Index", "Product");

            // Loại bỏ kiểm tra tự động các bảng liên kết để tránh lỗi ModelState không hợp lệ
            ModelState.Remove("OrderDetails");
            ModelState.Remove("OrderItems");
            ModelState.Remove("ApplicationUser");

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.TotalOrderAmount = cartItems.Sum(item => item.TotalPrice);

                // 🛠️ SỬA LỖI TẠI ĐÂY: Comment hoặc xóa bỏ dòng gán UserId dưới đây
                // order.UserId = userId; 

                // Thêm đơn hàng chính (Order) vào context trước để sinh ra Order.Id tự động
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Duyệt qua từng sản phẩm trong giỏ hàng để chuyển thành Chi tiết đơn hàng (OrderDetail)
                foreach (var item in cartItems)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id, // Link chính xác tới đơn hàng vừa tạo ở trên
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Product?.Price ?? 0
                    };
                    _context.OrderDetails.Add(orderDetail);
                }

                // Xóa sạch giỏ hàng trong database sau khi đã đặt hàng thành công
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();

                // Trả về đúng View "OrderCompleted" mà Duy đã coding ở trên
                return View("OrderCompleted", order);
            }

            // Nếu dữ liệu nhập vào form không hợp lệ, nạp lại danh sách để hiển thị lại View lỗi
            order.OrderItems = cartItems.Select(c => new OrderDetail
            {
                ProductId = c.ProductId,
                Quantity = c.Quantity,
                Price = c.Product?.Price ?? 0,
                Product = c.Product
            }).ToList();

            return View(order);
        }
    }
}