using System.ComponentModel.DataAnnotations;

namespace Webbanhang.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }

        // === THÊM THUỘC TÍNH NÀY ĐỂ SỬA LỖI Ở INDEX.CSHTML ===
        public decimal TotalPrice => (Product?.Price ?? 0) * Quantity;
    }
}