namespace Webbanhang.Models
{
    public class CartItem
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
        public decimal TotalPrice => (Product?.Price ?? 0) * Quantity;
    }
}