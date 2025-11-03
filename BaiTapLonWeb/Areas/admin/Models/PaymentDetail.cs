namespace BaiTapLonWeb.Areas.admin.Models
{
    public class PaymentDetail
    {
        public int ProductId { get; set; }
        public int PaymentId { get; set; }
        public string ProductImg { get; set; }
        public string ProductTitle { get; set; }
        public decimal Price { get; set; }
        public decimal PriceSale { get; set; }
        public int  Quantity { get; set; }
        public decimal Total {  get; set; }
        public DateTime CreateAt { get; set; }

    }
}
