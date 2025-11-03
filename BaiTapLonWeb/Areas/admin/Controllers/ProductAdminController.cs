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
    public class ProductAdminController : Controller
    {
        ProductAdminDAL productDAL = new ProductAdminDAL();
        CategoryAdminDAL categoryDAL = new CategoryAdminDAL();
        SupplierDAL supplierDAL = new SupplierDAL();
        // GET: ProductAdminController
        public ActionResult Index(int page = 1, string searchString = "", string sortOrder = "")
        {
            //Khai báo số lượng Row trong 1 trang
            int pageSize = 5;

            //Text hiển thị trong input sau khi tìm kiếm
            ViewData["CurrentFilter"] = searchString;
            // Lưu Column được sắp xếp
            ViewData["SortColumn"] = sortOrder;

            //Value trả về trong button Sắp xếp
            ViewData["IdSortParm"] = String.IsNullOrEmpty(sortOrder) ? "id_desc" : "";
            ViewData["TitleSortParm"] = sortOrder == "title" ? "title_desc" : "title";
            ViewData["PriceSortParm"] = sortOrder == "price" ? "price_desc" : "price";
            ViewData["PriceSaleSortParm"] = sortOrder == "pricesale" ? "price_desc" : "pricesale";
            ViewData["QuantitySortParm"] = sortOrder == "quantity" ? "quantity_desc" : "quantity";
            ViewData["RateSortParm"] = sortOrder == "rate" ? "rate_desc" : "rate";

            // Lấy danh sách Product sau khi phân trang
            List<ProductAdmin> products = new List<ProductAdmin>();
            products = productDAL.getProduct_Pagination(page, pageSize, searchString.Trim(), sortOrder);

            // Lấy số lượng Row sau khi truy vấn có thêm điều kiện (tìm kiếm)
            int numRows = productDAL.getCountRow_Pagination(page, pageSize, searchString.Trim());

            //Tính số lượng trang sẽ có (làm tròn lên, vd: 4.3 -> 5)
            double pageCount = (double)numRows / pageSize;
            int maxPage = (int)Math.Ceiling(pageCount);

            //Tạo model để hiển thị
            ProductAdminModel model = new ProductAdminModel();
            model.ProductAdmins = products;
            model.CurrentPageIndex = page;
            model.PageCount = maxPage;

            return View(model);
        }
        // GET: ProductAdminController/Details/5
        public ActionResult Details(int id)
        {
            // Lấy Thông tin Product từ Id
            ProductAdmin product = new ProductAdmin();
            product = productDAL.GetProductById(id);
            return View(product);
        }

        // GET: ProductAdminController/Create
        public ActionResult Create()
        {
            // Lấy danh sách Category từ DataBase
            var categories = categoryDAL.getAll() ?? new List<CategoryAdmin>();

            // Lấy danh sách Supplier từ DataBase
            var suppliers = supplierDAL.getAll() ?? new List<Supplier>();

            // Khởi tạo Model
            var productAddNew = new ProductFormAdmin
            {
                // Tạo danh sách Input Select cho Category
                ListCategory = categories.Select(c => new SelectListItem
                {
                    Text = c.Title,
                    Value = c.Id.ToString()
                }).ToList(),

                // Tạo danh sách Input Select cho Supplier
                ListSupplier = suppliers.Select(s => new SelectListItem
                {
                    Text = s.Title,
                    Value = s.Id.ToString()
                }).ToList()
            };

            return View(productAddNew);
        }

        // POST: ProductAdminController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductFormAdmin productAddNew, IFormFile Img)
        {
            try
            {
                //tự động lấy thời gian CreateAt và UpdateAt theo giờ hệ thống
                DateTime now = DateTime.Now;
                productAddNew.CreateAt = now;
                productAddNew.UpdateAt = now;
                //Upload Hinh
                if (Img == null)
                {
                    productAddNew.Img = "";
                }
                else
                {
                    var ImageName = ImageHelper.UpLoadImage(Img, "SanPham");
                    productAddNew.Img = ImageName;
                }
                //lấy Id Category
                int IdCategory = Convert.ToInt32(productAddNew.IdCategorySelected);
                productAddNew.CategoryId = IdCategory;
                int IdSupplier = Convert.ToInt32(productAddNew.IdSupplierSelected);
                productAddNew.SupplierId = IdSupplier;
                // truy vấn tới CSDL
                bool IsInserted = productDAL.AddNew(productAddNew);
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


        // GET: ProductAdminController/Edit/5
        public ActionResult Edit(int id)
        {
            // Lấy dữ liệu sản phẩm từ CSDL
            ProductAdmin product = productDAL.GetProductById(id);

            // Khởi tạo model ProductFormAdmin
            ProductFormAdmin productFormAdmin = new ProductFormAdmin
            {
                Id = product.Id,
                Title = product.Title,
                SupplierId = product.SupplierId,
                SupplierTitle = product.SupplierTitle,
                Content = product.Content,
                Detail = product.Detail,
                Img = product.Img,
                Price = product.Price,
                PriceSale = product.PriceSale,
                CategoryId = product.CategoryId,
                CategoryTitle = product.CategoryTitle,
                Quantity = product.Quantity,
                Rate = product.Rate,
                CreateAt = product.CreateAt,
                CreateBy = product.CreateBy,
                UpdateAt = product.UpdateAt,
                UpdateBy = product.UpdateBy
            };

            // Lấy danh sách Category và Supplier
            List<CategoryAdmin> categories = categoryDAL.getAll();
            List<Supplier> suppliers = supplierDAL.getAll();

            // Gán danh sách Category vào ListCategory
            productFormAdmin.ListCategory = categories.Select(c => new SelectListItem
            {
                Text = c.Title,
                Value = c.Id.ToString(),  // Convert Id to string
                Selected = c.Id.ToString() == productFormAdmin.CategoryId.ToString()  // Check if this category is selected
            }).ToList();

            // Gán danh sách Supplier vào ListSupplier
            productFormAdmin.ListSupplier = suppliers.Select(s => new SelectListItem
            {
                Text = s.Title,
                Value = s.Id.ToString(),  // Convert Id to string
                Selected = s.Id.ToString() == productFormAdmin.SupplierId.ToString()  // Check if this supplier is selected
            }).ToList();

            return View(productFormAdmin);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ProductFormAdmin productEdit, IFormFile ImageUpload)
        {
            try
            {
                //tự động lấy thời gian UpdateAt theo giờ hệ thống
                DateTime now = DateTime.Now;
                productEdit.UpdateAt = now;
                //Nếu có hình ảnh được Upload
                if (ImageUpload != null)
                {
                    //Upload Hinh
                    var ImageName = ImageHelper.UpLoadImage(ImageUpload, "SanPham");
                    productEdit.Img = ImageName;
                }
                else
                {
                    // Giữ nguyên hình ảnh cũ nếu không có hình ảnh mới
                    productEdit.Img = productDAL.GetProductById(id).Img;
                }
                //lấy Id Category
                int IdCategory = Convert.ToInt32(productEdit.IdCategorySelected);
                productEdit.CategoryId = IdCategory;
                int IdSupplier = Convert.ToInt32(productEdit.IdSupplierSelected);
                productEdit.SupplierId = IdSupplier;
                // truy vấn tới CSDL
                bool IsInserted = productDAL.UpdateProduct(productEdit, id);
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
        // GET: ProductAdminController/Delete/5
        public ActionResult Delete(int id)
        {// Lấy Thông tin Product từ Id
            ProductAdmin product = new ProductAdmin();
            product = productDAL.GetProductById(id);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                //Truy vấn SQL
                var IsSuccess = productDAL.DeleteProduct(id);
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
