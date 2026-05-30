using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webbanhang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên xe không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá xe không được để trống")]
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public string? ImageUrl { get; set; } // Ảnh chính

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Navigation property cho ảnh phụ (từ bảng ProductImages)
        public List<ProductImage>? Images { get; set; }

        // Chứa danh sách URL ảnh để View dễ dàng render (Không lưu trực tiếp cột này vào DB Products)
        [NotMapped]
        public List<string>? ImageUrls { get; set; }
    }
}