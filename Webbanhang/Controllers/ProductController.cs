using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization; // 1. Thư viện bắt buộc để dùng phân quyền
using Webbanhang.Models;
using Webbanhang.Repositories;

namespace Webbanhang.Controllers
{
    [Authorize] // Ép buộc phải Đăng nhập mới được vào các hàm trong Controller này
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _env;

        public ProductController(IProductRepository productRepository, ICategoryRepository categoryRepository, IWebHostEnvironment env)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _env = env;
        }

        // =================================================================
        // QUYỀN TRUY CẬP: TẤT CẢ TÀI KHOẢN ĐÃ ĐĂNG NHẬP
        // =================================================================

        // HÀM INDEX - DANH SÁCH SẢN PHẨM VÀ LỌC THEO HÃNG
        public async Task<IActionResult> Index(int? brandFilter)
        {
            var products = await _productRepository.GetAllAsync();

            if (brandFilter.HasValue && brandFilter.Value > 0)
            {
                products = products.Where(p => p.CategoryId == brandFilter.Value).ToList();
            }

            return View(products);
        }

        // HÀM CHI TIẾT
        public async Task<IActionResult> Display(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            if (product.Images != null)
            {
                product.ImageUrls = product.Images.Select(img => img.Url).ToList();
            }
            return View(product);
        }

        // =================================================================
        // QUYỀN TRUY CẬP: CHỈ DÀNH RIÊNG CHO QUẢN TRỊ VIÊN (ADMIN)
        // =================================================================

        // HÀM THÊM - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // HÀM THÊM - POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(Product product, IFormFile mainImage, List<IFormFile> subImages)
        {
            if (ModelState.IsValid)
            {
                if (mainImage != null) product.ImageUrl = await SaveImage(mainImage);

                if (subImages != null && subImages.Count > 0)
                {
                    product.Images = new List<ProductImage>();
                    foreach (var file in subImages)
                    {
                        var url = await SaveImage(file);
                        product.Images.Add(new ProductImage { Url = url });
                    }
                }
                await _productRepository.AddAsync(product);
                return RedirectToAction(nameof(Index));
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        // HÀM UPDATE - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // HÀM UPDATE - POST
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, Product product, IFormFile? mainImage)
        {
            ModelState.Remove("Category");
            ModelState.Remove("Images");
            ModelState.Remove("ImageUrls");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProduct = await _productRepository.GetByIdAsync(product.Id);
                    if (existingProduct == null) return NotFound();

                    if (mainImage != null) existingProduct.ImageUrl = await SaveImage(mainImage);
                    else existingProduct.ImageUrl = product.ImageUrl;

                    existingProduct.Name = product.Name;
                    existingProduct.Price = product.Price;
                    existingProduct.Description = product.Description;
                    existingProduct.CategoryId = product.CategoryId;

                    await _productRepository.UpdateAsync(existingProduct);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra: " + ex.Message);
                }
            }
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // HÀM XÓA - GET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // HÀM XÓA - POST
        [HttpPost, ActionName("DeleteConfirmed")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productRepository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // HÀM HỖ TRỢ LƯU ẢNH
        private async Task<string> SaveImage(IFormFile image)
        {
            var savePath = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            using (var fileStream = new FileStream(Path.Combine(savePath, fileName), FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return "/images/" + fileName;
        }
    }
}