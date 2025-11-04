namespace BaiTapLonWeb.Models
{
   
        public class Payment
        {
            public int Id { get; set; }
            public int CustomerId { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public DateTime CreateAt { get; set; }
            public double Total { get; set; }
        }
    public class PaymentDetailViewModel
    {
        public Payment? Payment { get; set; }
        public List<PaymentDetailItem> Items { get; set; } = new();
    }

    public class PaymentDetailItem
    {
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public int Price { get; set; }
        public float Total { get; set; }
    }


}
