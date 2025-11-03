using System.ComponentModel.DataAnnotations;

namespace BaiTapLonWeb.Areas.admin.Models
{
    public class CategoryAdmin
    {
        [Key]
        [Display(Name = "Mã loại sản phẩm")]
        public int Id { get; set; }
        [Required(ErrorMessage = "*")]
        [MaxLength(100, ErrorMessage = "Tối đa 100 kí tự")]
        [Display(Name = "Tên loại sản phẩm ")]
        public string Title { get; set; }
        [Required(ErrorMessage = "*")]
        [MaxLength(500, ErrorMessage = "Tối đa 500 kí tự")]
        [Display(Name = "Nội dung")]
        public string Content { get; set; }
        [Display(Name = "Biểu tượng")]

        public string SeoTitle { get; set; }
        [Display(Name = "Mô tả Seo")]
        public string SeoDescription { get; set; }
        [Display(Name = "Từ khóa Seo")]
        public string SeoKeyWords { get; set; }
        [Display(Name = "Tạo lúc ")]
        public DateTime CreateAt { get; set; }
        [Display(Name = "Tạo bởi")]
        public string CreateBy { get; set; }
        [Display(Name = "Cập nhật lúc")]
        public DateTime UpdateAt { get; set; }
        [Display(Name = "Cập nhật bởi")]
        public string UpdateBy { get; set; }    
    }
}
