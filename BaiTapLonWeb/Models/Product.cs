using System.ComponentModel.DataAnnotations;

namespace BaiTapLonWeb.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int SupplierId { get; set; }

        public string SupplierTitle { get; set; }
        public string Content { get; set; }
        public string Detail { get; set; }
        public string Img { get; set; }

        public decimal Price { get; set; }
   
        public decimal PriceSale { get; set; }

        public int Quantity { get; set; }

        public int CategoryId { get; set; }

       
        public string CategoryTitle { get; set; }

        public double Rate { get; set; }

       
        public DateTime CreateAt { get; set; }

        public string CreateBy { get; set; }

       
        public DateTime UpdateAt { get; set; }

        
        public string UpdateBy { get; set; }
    }
    public class ProductPagination
    {
        public List<Product> Products { get; set; }
        public int CurrentPageIndex { get; set; }
        public int PageCount { get; set; }
    }
}

