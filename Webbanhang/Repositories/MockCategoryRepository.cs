using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public class MockCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categoryList;

        public MockCategoryRepository()
        {
            _categoryList = new List<Category>
            {
                new Category { Id = 1, Name = "Ferrari" },
                new Category { Id = 2, Name = "Lamborghini" },
                new Category { Id = 3, Name = "Porsche" },
                new Category { Id = 4, Name = "Rolls-Royce" },
                new Category { Id = 5, Name = "Mercedes-AMG" },
                new Category { Id = 6, Name = "Bentley" },
                new Category { Id = 7, Name = "BMW M-Series" },
                new Category { Id = 8, Name = "Tesla" }
            };
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryList;
        }
    }
}