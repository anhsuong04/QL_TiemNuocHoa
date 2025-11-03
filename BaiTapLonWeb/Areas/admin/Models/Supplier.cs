using System.ComponentModel.DataAnnotations;

namespace BaiTapLonWeb.Areas.admin.Models
{
    public class Supplier
    {
        [Key]
        [Display(Name = "Mã nhà cung cấp")]
        public int Id { get; set; }
        [Required]
        [MaxLength(150, ErrorMessage = "Tối đa 150 kí tự")]
        [Display(Name = "Tên nhà cung cấp")]

        public string Title { get; set; }
        [Display(Name = "Hình ảnh ")]

        public string Img { get; set; }
        [Display(Name = "Số điện thoại")]

        public string Phone { get; set; }
        [Display(Name = "Email")]

        public string Email { get; set; }
        [Display(Name = "Tạo lúc")]

        public DateTime CreateAt { get; set; }
        [Display(Name = "Tạo bởi")]

        public string CreateBy { get; set; }

    }
}
