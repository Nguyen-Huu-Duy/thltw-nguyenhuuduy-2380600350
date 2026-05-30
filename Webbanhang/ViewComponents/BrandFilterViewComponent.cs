using Microsoft.AspNetCore.Mvc;
using Webbanhang.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Webbanhang.ViewComponents
{
    public class BrandFilterViewComponent : ViewComponent
    {
        private readonly ICategoryRepository _categoryRepository;

        public BrandFilterViewComponent(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? selectedId)
        {
            // Lấy tất cả danh mục từ Database
            var categories = await _categoryRepository.GetAllAsync();

            // Chuyển đổi sang SelectListItem để hiển thị trên Dropdown
            var items = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name,
                Selected = c.Id == selectedId
            }).ToList();

            return View(items);
        }
    }
}