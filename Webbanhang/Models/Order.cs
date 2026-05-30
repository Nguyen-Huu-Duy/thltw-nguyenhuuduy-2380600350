using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Webbanhang.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        public string? CustomerName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string? Phone { get; set; }

        // === THÊM THUỘC TÍNH NÀY ĐỂ SỬA LỖI TẠI CHECKOUT.CSHTML ===
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string? Address { get; set; }

        // === THÊM THUỘC TÍNH NÀY ĐỂ SỬA LỖI TẠI ORDERSUCCESS.CSHTML ===
        public decimal TotalOrderAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public List<OrderDetail> OrderItems { get; set; } = new List<OrderDetail>();
    }
}