namespace BaiTapLonWeb.Areas.admin.Models
{
    public class Dashboard
    {
        public int CategoryCount { get; set; }
        public int SupplierCount { get; set; }
        public int ProductCount { get; set; }
        public int CustomerCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<decimal> MonthlyRevenue { get; set; } 
        public List<int> MonthlyPayments { get; set; } 
    }
}
