using System.Collections.Generic;
using System.Linq;
using Webbanhang.Models;

namespace Webbanhang.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public MockProductRepository()
        {
            _products = new List<Product>
            {
                // Phân khúc Siêu xe Thể thao
                new Product { Id = 1, Name = "Ferrari SF90 Stradale", CategoryId = 1, Price = 510000, Description = "Siêu xe Plug-in Hybrid đầu tiên của Ferrari.", ImageUrl = "https://images.unsplash.com/photo-1583121274602-3e2820c69888?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 2, Name = "Lamborghini Aventador SVJ", CategoryId = 2, Price = 560000, Description = "Động cơ V12 hút khí tự nhiên huyền thoại.", ImageUrl = "https://images.unsplash.com/photo-1621135802920-133df287f89c?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 3, Name = "Porsche 911 GT3 RS", CategoryId = 3, Price = 223000, Description = "Cỗ máy tối ưu hóa cho đường đua.", ImageUrl = "https://images.unsplash.com/photo-1705602492167-96a4a60cb7db?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 4, Name = "McLaren 720S Spider", CategoryId = 3, Price = 315000, Description = "Thiết kế khí động học siêu nhẹ.", ImageUrl = "https://images.unsplash.com/photo-1562591188-5284064da1f1?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 5, Name = "Aston Martin DBS Volante", CategoryId = 3, Price = 330000, Description = "Tuyệt tác thiết kế quý tộc Anh Quốc.", ImageUrl = "https://images.unsplash.com/photo-1606016159991-dfe4f2746ad5?auto=format&fit=crop&w=600&q=80" },

                // Phân khúc SUV Hạng Sang & Siêu Sang
                new Product { Id = 6, Name = "Rolls-Royce Cullinan", CategoryId = 4, Price = 355000, Description = "Đỉnh cao của sự xa xỉ.", ImageUrl = "https://images.unsplash.com/photo-1632245889029-e406faaa34cd?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 7, Name = "Lamborghini Urus Performante", CategoryId = 2, Price = 260000, Description = "Siêu SUV mang DNA xe đua.", ImageUrl = "https://images.unsplash.com/photo-1676300194488-886ecffc3a50?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 8, Name = "Mercedes-AMG G63", CategoryId = 5, Price = 179000, Description = "Ông vua địa hình sang trọng.", ImageUrl = "https://images.unsplash.com/photo-1520050206274-a1ae446cb3cc?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 9, Name = "Range Rover SV Autobiography", CategoryId = 5, Price = 220000, Description = "Không gian nội thất thương gia.", ImageUrl = "https://images.unsplash.com/photo-1609521263047-f8f205293f24?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 10, Name = "Bentley Bentayga EWB", CategoryId = 6, Price = 230000, Description = "Phiên bản trục cơ sở kéo dài.", ImageUrl = "https://images.unsplash.com/photo-1627454820516-dc767bcb4d3e?auto=format&fit=crop&w=600&q=80" },

                // Phân khúc Xe Điện
                new Product { Id = 11, Name = "Tesla Model S Plaid", CategoryId = 8, Price = 90000, Description = "Sức mạnh từ 3 động cơ điện.", ImageUrl = "https://images.unsplash.com/photo-1614162692292-7ac56d7f7f1e?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 12, Name = "Porsche Taycan Turbo S", CategoryId = 3, Price = 195000, Description = "Mẫu xe thuần điện Stuttgart.", ImageUrl = "https://images.unsplash.com/photo-1611245793484-fe45be8f8bd6?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 13, Name = "Audi e-tron GT", CategoryId = 3, Price = 105000, Description = "Vẻ đẹp đến từ tương lai.", ImageUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 14, Name = "Lucid Air Sapphire", CategoryId = 8, Price = 250000, Description = "Siêu sedan điện hạng sang.", ImageUrl = "https://images.unsplash.com/photo-1695662137682-12502699318b?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 15, Name = "BMW i7 M70 xDrive", CategoryId = 7, Price = 168000, Description = "Công nghệ xe điện BMW.", ImageUrl = "https://images.unsplash.com/photo-1695664532279-bb7d110f0556?auto=format&fit=crop&w=600&q=80" },

                // Phân khúc Sedan
                new Product { Id = 16, Name = "Mercedes-Maybach S680", CategoryId = 5, Price = 235000, Description = "Đỉnh cao thủ công Maybach.", ImageUrl = "https://images.unsplash.com/photo-1618843479313-40f8afb4b4d8?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 17, Name = "Rolls-Royce Ghost", CategoryId = 4, Price = 348000, Description = "Triết lý 'Post Opulence'.", ImageUrl = "https://images.unsplash.com/photo-1637936744837-18451b6a71cb?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 18, Name = "Bentley Flying Spur Speed", CategoryId = 6, Price = 260000, Description = "Sedan siêu sang thể thao.", ImageUrl = "https://images.unsplash.com/photo-1580273916550-e323be2ae537?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 19, Name = "BMW 8 Series Gran Coupe", CategoryId = 7, Price = 90000, Description = "Sự pha trộn giữa Sedan và Coupe.", ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?auto=format&fit=crop&w=600&q=80" },
                new Product { Id = 20, Name = "Maserati Quattroporte Trofeo", CategoryId = 7, Price = 155000, Description = "Trái tim mãnh thú nước Ý.", ImageUrl = "https://images.unsplash.com/photo-1610647752706-3bb12232b3ab?auto=format&fit=crop&w=600&q=80" }
            };
        }

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Description = product.Description;
                existing.ImageUrl = product.ImageUrl;
                existing.CategoryId = product.CategoryId;
            }
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null) _products.Remove(product);
        }
    }
}