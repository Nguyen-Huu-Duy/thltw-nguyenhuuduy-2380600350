using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product? GetById(int id); // Đã sửa thành Product?
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}