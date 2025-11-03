namespace BaiTapLonWeb.Models
{
    public class CartItem
    {
        public int IdProduct { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public decimal Price { get; set; }
        public decimal PriceSale { get; set; }
        public double Rate { get; set; }
        public int Quantity { get; set; }
        public decimal Total => PriceSale * Quantity;
    }
}
