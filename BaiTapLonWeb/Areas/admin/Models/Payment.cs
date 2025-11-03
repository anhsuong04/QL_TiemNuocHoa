namespace BaiTapLonWeb.Areas.admin.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CustomerImg { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }   
        public DateTime CreateAt { get; set; }
        public decimal Total { get; set; }
        public List<PaymentDetail> PaymentDetail { get; set; } = new List<PaymentDetail>();
       
    }
    public class PaymentAdminModel
    {

        public List<Payment> Payment { get; set; }

        public int CurrentPageIndex { get; set; }


        public int PageCount { get; set; }
    }
}
