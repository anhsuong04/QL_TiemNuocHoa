using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BaiTapLonWeb.Areas.admin.Models
{
    public class ProductAdmin
    {
        [Key]
        [Display(Name = "Mã sản phẩm")]
        public int Id { get; set; }

        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "*")]
        [MaxLength(100, ErrorMessage = "Tối đa 100 kí tự")]
        public string Title { get; set; }

        [Display(Name = "Mã nhà cung cấp")]
        [Required(ErrorMessage = "*")]
        public int SupplierId { get; set; }

        [Display(Name = "Tên nhà cung cấp")]
        [Required(ErrorMessage = "*")]
        public string SupplierTitle { get; set; }

        [Display(Name = "Nội dung")]
        [Required(ErrorMessage = "*")]
        [MaxLength(500, ErrorMessage = "Tối đa 500 kí tự")]
        public string Content { get; set; }
        [Display(Name = "Chi tiết")]
        [Required(ErrorMessage = "*")]
        [MaxLength(500, ErrorMessage = "Tối đa 500 kí tự")]
        public string Detail { get; set; }
        [Display(Name = "Hình ảnh")]
        public string Img { get; set; }

        [Display(Name = "Giá")]
        [Required(ErrorMessage = "*")]
        public decimal Price { get; set; }

        [Display(Name = "Giảm giá")]
        [Required(ErrorMessage = "*")]
        public decimal PriceSale { get; set; }

        [Display(Name = "Số lượng")]
        [Required(ErrorMessage = "*")]
        public int Quantity { get; set; }

        [Display(Name = "Mã loại sản phẩm")]
        [Required(ErrorMessage = "*")]
        public int CategoryId { get; set; }

        [Display(Name = "Tên loại sản phẩm ")]
        public string CategoryTitle { get; set; }

        [Display(Name = "Đánh giá")]
        [Required(ErrorMessage = "*")]
        public double Rate { get; set; }

        [Display(Name = "Tạo lúc")]
        public DateTime CreateAt { get; set; }

        [Display(Name = "Tạo bởi")]
        public string CreateBy { get; set; }

        [Display(Name = "Cập nhật lúc")]
        public DateTime UpdateAt { get; set; }

        [Display(Name = "Cập nhật bởi")]
        public string UpdateBy { get; set; }
    }

    public class ProductFormAdmin : ProductAdmin
    {
        [Display(Name = "Category Id")]
        public string IdCategorySelected { get; set; }

        [Display(Name = "Supplier Id")]
        public string IdSupplierSelected { get; set; }

        public List<SelectListItem>? ListCategory { get; set; }
        public List<SelectListItem>? ListSupplier { get; set; }
    }
    public class ProductAdminModel
    {

        public List<ProductAdmin> ProductAdmins { get; set; }

        public int CurrentPageIndex { get; set; }

      
        public int PageCount { get; set; }
    }
}
