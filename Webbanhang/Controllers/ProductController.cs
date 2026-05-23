using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Webbanhang.Models;
using Webbanhang.Repositories;

namespace Webbanhang.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        // Load danh sách hãng xe cho layout
        private void LoadLayoutBrands(int? selectedBrandId = null)
        {
            var categories = _categoryRepository.GetAllCategories();

            ViewBag.Brands = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = selectedBrandId.HasValue && c.Id == selectedBrandId.Value
            }).ToList();
        }

        // =========================
        // DANH SÁCH SẢN PHẨM
        // =========================
        public IActionResult Index(string searchString, int? brandFilter)
        {
            var products = _productRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                products = products.Where(p =>
                    (p.Name != null && p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (p.Description != null && p.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)));
            }

            if (brandFilter.HasValue)
            {
                products = products.Where(p => p.CategoryId == brandFilter.Value);
            }

            // Dòng này cực kỳ quan trọng để đổ dữ liệu vào Dropdown trong Layout
            LoadLayoutBrands(brandFilter);

            ViewData["CurrentSearch"] = searchString;
            return View(products);
        }

        // =========================
        // CHI TIẾT SẢN PHẨM
        // =========================
        public IActionResult Display(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return NotFound();

            LoadLayoutBrands();

            return View(product);
        }

        // =========================
        // GIAO DIỆN THÊM
        // =========================
        public IActionResult Add()
        {
            var categories = _categoryRepository.GetAllCategories();

            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            LoadLayoutBrands();

            return View();
        }

        // =========================
        // XỬ LÝ THÊM
        // =========================
        [HttpPost]
        public async Task<IActionResult> Add(
            Product product,
            IFormFile mainImage,
            List<IFormFile> subImages)
        {
            if (ModelState.IsValid)
            {
                // Ảnh chính
                if (mainImage != null && mainImage.Length > 0)
                {
                    product.ImageUrl = await SaveFile(mainImage);
                }

                // Ảnh phụ
                if (subImages != null && subImages.Count > 0)
                {
                    product.ImageUrls = new List<string>();

                    foreach (var file in subImages)
                    {
                        if (file.Length > 0)
                        {
                            product.ImageUrls.Add(await SaveFile(file));
                        }
                    }
                }

                _productRepository.Add(product);

                return RedirectToAction("Index");
            }

            var categories = _categoryRepository.GetAllCategories();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name",
                product.CategoryId);

            LoadLayoutBrands(product.CategoryId);

            return View(product);
        }

        // =========================
        // GIAO DIỆN UPDATE
        // =========================
        public IActionResult Update(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return NotFound();

            var categories = _categoryRepository.GetAllCategories();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name",
                product.CategoryId);

            LoadLayoutBrands(product.CategoryId);

            return View(product);
        }

        // =========================
        // XỬ LÝ UPDATE
        // =========================
        [HttpPost]
        public async Task<IActionResult> Update(Product product, IFormFile mainImage)
        {
            if (ModelState.IsValid)
            {
                if (mainImage != null && mainImage.Length > 0)
                {
                    product.ImageUrl = await SaveFile(mainImage);
                }

                _productRepository.Update(product);

                return RedirectToAction("Index");
            }

            var categories = _categoryRepository.GetAllCategories();

            ViewBag.Categories = new SelectList(
                categories,
                "Id",
                "Name",
                product.CategoryId);

            LoadLayoutBrands(product.CategoryId);

            return View(product);
        }

        // =========================
        // GIAO DIỆN XOÁ
        // =========================
        public IActionResult Delete(int id)
        {
            var product = _productRepository.GetById(id);

            if (product == null)
                return NotFound();

            LoadLayoutBrands();

            return View(product);
        }

        // =========================
        // XỬ LÝ XOÁ
        // =========================
        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            _productRepository.Delete(id);

            return RedirectToAction("Index");
        }

        // =========================
        // SAVE FILE
        // =========================
        private async Task<string> SaveFile(IFormFile file)
        {
            var imagesFolder = Path.Combine(
                _webHostEnvironment.WebRootPath,
                "images");

            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            var uniqueFileName =
                Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);

            var filePath = Path.Combine(imagesFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/images/" + uniqueFileName;
        }
    }
}