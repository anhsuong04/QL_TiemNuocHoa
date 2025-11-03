using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BaiTapLonWeb.Areas.admin.DAL;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Helper;

namespace QL_TIEMNUOCHOA.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Administrator")]
    public class SupplierController : Controller
    {
        SupplierDAL supplierDAL = new SupplierDAL();
        // GET: CategoryAdminController
        public ActionResult Index()
        {
            List<Supplier> suppliers = new List<Supplier>();
            suppliers = supplierDAL.getAll();
            return View(suppliers);
        }
        // GET: SupplierController/Details/5
        public ActionResult Details(int id)
        {
            Supplier supplier = new Supplier();
            supplier = supplierDAL.getSupplierById(id);
            return View(supplier);
        }

        // GET: SupplierController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SupplierController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Supplier supplierNew, IFormFile Img)
        {
            try
            {
                //tự động lấy thời gian CreateAt và UpdateAt theo giờ hệ thống
                DateTime now = DateTime.Now;

                supplierNew.CreateAt = now;
             
                //Upload Hinh
                if (Img == null)
                {
                    supplierNew.Img = "";
                }
                else
                {
                    var ImageName = ImageHelper.UpLoadImage(Img, "SanPham");
                    supplierNew.Img = ImageName;
                }

                // truy vấn tới CSDL
                bool IsInserted = supplierDAL.AddNew(supplierNew);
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

        // GET: SupplierController/Edit/5
        public ActionResult Edit(int id)
        {
            Supplier supplier = new Supplier();
            supplier = supplierDAL.getSupplierById(id);
            return View(supplier);
        }

        // POST: SupplierController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Supplier supplierNew, IFormFile ImageUpload)
        {
            try
            {
                bool IsInserted = false;
                
                    Console.WriteLine("Update Supplier Id = ", id);
                    DateTime now = DateTime.Now;
                    IsInserted = supplierDAL.updateSupplierById(id,supplierNew);
                    if (ImageUpload != null)
                    {
                        //Upload Hinh
                        var ImageName = ImageHelper.UpLoadImage(ImageUpload, "SanPham");
                        supplierNew.Img = ImageName;
                    }
                    else
                    {
                    // Giữ nguyên hình ảnh cũ nếu không có hình ảnh mới
                    supplierNew.Img = supplierDAL.getSupplierById(id).Img;
                    }
                    if (IsInserted)
                        {
                            Console.WriteLine("Update Success");
                            TempData["SuccessMessage"] = "Insert Success";
                        }
                    else
                        {
                            Console.WriteLine("Update Fail");
                            TempData["ErrorMessage"] = "Insert Fail";
                        }
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Update error " + ex.Message);
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }

        // GET: SupplierController/Delete/5
        public ActionResult Delete(int id)
        {
            Supplier supplier = new Supplier();
            supplier = supplierDAL.getSupplierById(id);
            return View(supplier);
        }

        // POST: SupplierController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                bool IsInserted = false;
                if (ModelState.IsValid)
                {
                    Console.WriteLine("Update Category Id = ", id);
                    IsInserted = supplierDAL.deleteSupplierById(id);
                    if (IsInserted)
                    {
                        Console.WriteLine("Delete Success");
                        TempData["SuccessMessage"] = "Delete Success";
                    }
                    else
                    {
                        Console.WriteLine("Delete Fail");
                        TempData["ErrorMessage"] = "Delete Fail";
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Delete error " + ex.Message);
                TempData["ErrorMessage"] = ex.Message;
                return View();
            }
        }
    }
    
}
