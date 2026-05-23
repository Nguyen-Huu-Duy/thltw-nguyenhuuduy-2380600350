using System.ComponentModel.DataAnnotations;

namespace Webbanhang.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Họ Tên")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Số điện thoại")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Địa chỉ giao hàng")]
        public string? Address { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalOrderAmount { get; set; }
        public string Status { get; set; } = "Chờ xử lý";
        public List<OrderDetail> OrderItems { get; set; } = new List<OrderDetail>();
    }
}