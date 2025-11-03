using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Models;

namespace BaiTapLonWeb.Controllers
{
    public class ProductController : Controller
    {
        ProductDAL productDAL = new ProductDAL();
        public IActionResult Index(int? idCategory,int? idSupplier,int page = 1, string sortOrder = "", string searchString = "")
        {
            //Khai báo số lượng Row trong 1 trang
            int pageSize = 5;

            // Lưu Id Category 
            ViewData["IdCategory"] = idCategory;
            ViewData["IdSupplier"] = idSupplier;
            //Text hiển thị trong input sau khi tìm kiếm
            ViewData["CurrentFilter"] = searchString;
            // Lưu Cột được sắp xếp
            ViewData["SortColumn"] = sortOrder;
            // Lấy danh sách Product sau khi phân trang
            List<Product> products = new List<Product>();
            products = productDAL.GetProducts_Pagination(idCategory,idSupplier, page, pageSize,sortOrder, searchString.Trim());

            //Lấy tổng số lượng Product
            int rowCount = productDAL.GetListProduct(idCategory,idSupplier).Count();
            // Lấy số lượng Row sau khi truy vấn có thêm điều kiện (tìm kiếm)
            int numRows = productDAL.getCountRow_Pagination(page, pageSize, searchString.Trim());
            //Tính số lượng trang
            double pageCount = (double)rowCount / pageSize;
            int maxPage = (int)Math.Ceiling(pageCount);

            //Tạo model để hiển thị
            ProductPagination model = new ProductPagination();
            model.Products= products;
            model.CurrentPageIndex = page;
            model.PageCount = maxPage;

            return View(model);
        }
        public IActionResult Detail(int id)
        {
            Product product = new Product();
            product = productDAL.GetProductById(id);
            return View(product);
        }
    }
}
