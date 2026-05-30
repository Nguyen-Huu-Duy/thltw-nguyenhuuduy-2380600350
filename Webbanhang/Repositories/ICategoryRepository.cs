using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public interface ICategoryRepository
    {
        // Thêm dòng này để fix lỗi ProductController

        IEnumerable<Category> GetAllCategories();
        Task<IEnumerable<Category>> GetAllAsync();

        // Các hàm khác (nếu có)
        Category GetById(int id);
        void Add(Category category);
        void Update(Category category);
        void Delete(int id);
    }
}