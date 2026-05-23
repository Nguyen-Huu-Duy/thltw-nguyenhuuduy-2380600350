using System.ComponentModel.DataAnnotations;

namespace Webbanhang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(100)]
        public string? Name { get; set; }

        [Range(0.01, 10000.00, ErrorMessage = "Giá phải nằm trong khoảng từ 0.01 đến 10000")]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public int CategoryId { get; set; }

        // Tính năng nâng cao: Lưu đường dẫn ảnh dưới dạng chuỗi chuỗi
        public string? ImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }
    }
}