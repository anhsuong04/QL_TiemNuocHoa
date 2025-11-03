using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BaiTapLonWeb.Areas.admin.DAL;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Helper;
namespace BaiTapLonWeb.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Administrator")]
    public class CustomerController : Controller
    {
        CustomerDAL customerDAL = new CustomerDAL();
        public ActionResult Index(int page = 1, string searchString = "")
        {
            //Khai báo số lượng Row trong 1 trang
            int pageSize = 5;

            //Text hiển thị trong input sau khi tìm kiếm
            ViewData["CurrentFilter"] = searchString;


            // Lấy danh sách Product sau khi phân trang
            List<Customer> customer = new List<Customer>();
            customer = customerDAL.getCustomer_Pagination(page, pageSize, searchString.Trim());

            // Lấy số lượng Row sau khi truy vấn có thêm điều kiện (tìm kiếm)
            int numRows = customerDAL.getCountRow_Pagination(page, pageSize, searchString.Trim());

            //Tính số lượng trang sẽ có (làm tròn lên, vd: 4.3 -> 5)
            double pageCount = (double)numRows / pageSize;
            int maxPage = (int)Math.Ceiling(pageCount);

            //Tạo model để hiển thị
            CustomerAdminModel model = new CustomerAdminModel();
            model.Customers = customer;
            model.CurrentPageIndex = page;
            model.PageCount = maxPage;

            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        // POST: CategoryAdminController /Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Customer customerAddNew, IFormFile Img)
        {
            try
            {
                //tự động lấy thời gian CreateAt và UpdateAt theo giờ hệ thống
                DateTime now = DateTime.Now;

                customerAddNew.UpdateAt = now;
                customerAddNew.RegisterAt = now;
                //Upload Hinh
                if (Img == null)
                {
                    customerAddNew.Img = "";
                }
                else
                {
                    var ImageName = ImageHelper.UpLoadImage(Img, "KhachHang");
                    customerAddNew.Img = ImageName;
                }

                // truy vấn tới CSDL
                bool IsInserted = customerDAL.AddNew(customerAddNew);
                // Kiểm tra truy vấn SQL thành công hay không?
                if (IsInserted)
                {
                    // Truy vấn Thành công
                    Console.WriteLine("Insert Product Success");
                    TempData["SuccessMessage"] = "Insert Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Truy vấn Thất bại
                    Console.WriteLine("Insert Product Fail");
                    TempData["ErrorMessage"] = "Insert Fail";
                    return View();
                }
            }
            catch (Exception ex)
            {
                //Error
                Console.WriteLine("Insert Product error ", ex.Message);
                return View();
            }
        }
        // GET: ProductAdminController/Details/5
        public ActionResult Details(int id)
        {
            // Lấy Thông tin Product từ Id
            Customer customer = new Customer();
            customer = customerDAL.GetCustomerById(id);
            return View(customer);
        }
        public ActionResult Edit(int id)
        {
            Customer customer = new Customer();
            customer = customerDAL.GetCustomerById(id); ;
            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Customer customerEdit, IFormFile ImageUpload)
        {
            try
            {
                //tự động lấy thời gian UpdateAt theo giờ hệ thống
                DateTime now = DateTime.Now;
                customerEdit.UpdateAt = now;
                //Nếu có hình ảnh được Upload
                if (ImageUpload != null)
                {
                    //Upload Hinh
                    var ImageName = ImageHelper.UpLoadImage(ImageUpload, "KhachHang");
                    customerEdit.Img = ImageName;
                }
                else
                {
                    // Giữ nguyên hình ảnh cũ nếu không có hình ảnh mới
                    customerEdit.Img = customerDAL.GetCustomerById(id).Img;
                }
              
                // truy vấn tới CSDL
                bool IsInserted = customerDAL.UpdateCustomer(customerEdit, id);
                // Kiểm tra truy vấn SQL thành công hay không?
                if (IsInserted)
                {
                    // Truy vấn Thành công
                    Console.WriteLine("Update Product Success");
                    TempData["SuccessMessage"] = "Update Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Truy vấn Thất bại
                    Console.WriteLine("Update Product Fail");
                    TempData["ErrorMessage"] = "Update Fail";
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Delete(int id)
        {
            Customer customer = new Customer();
            customer = customerDAL.GetCustomerById(id); ;
            return View(customer);
        }
        // POST: ProductAdminController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                
                var IsSuccess = customerDAL.DeleteCustomer(id);
                // Kiểm tra truy vấn SQL thành công hay không?
                if (IsSuccess)
                {
                    // Truy vấn Thành công
                    Console.WriteLine("Delete Product Success");
                    TempData["SuccessMessage"] = "Update Success";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Truy vấn Thất bại
                    Console.WriteLine("Delete Product Fail");
                    TempData["ErrorMessage"] = "Update Fail";
                    return View();
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
