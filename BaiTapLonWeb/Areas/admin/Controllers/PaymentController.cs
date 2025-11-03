using BaiTapLonWeb.Areas.admin.DAL;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static BaiTapLonWeb.Areas.admin.Models.Payment;

namespace BaiTapLonWeb.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Administrator")]
    public class PaymentController : Controller
    {
        PaymentDAL paymentDAL = new PaymentDAL();
        public ActionResult Index(int page = 1, string searchString = "")
        {
            //Khai báo số lượng Row trong 1 trang
            int pageSize = 5;

            //Text hiển thị trong input sau khi tìm kiếm
            ViewData["CurrentFilter"] = searchString;

            // Lấy danh sách Product sau khi phân trang
            List<Payment> payment = new List<Payment>();
            payment = paymentDAL.getPayment_Pagination(page, pageSize, searchString.Trim());

            // Lấy số lượng Row sau khi truy vấn có thêm điều kiện (tìm kiếm)
            int numRows = paymentDAL.getCountRow_Pagination(page, pageSize, searchString.Trim());

            //Tính số lượng trang sẽ có (làm tròn lên, vd: 4.3 -> 5)
            double pageCount = (double)numRows / pageSize;
            int maxPage = (int)Math.Ceiling(pageCount);

            //Tạo model để hiển thị
            PaymentAdminModel model = new PaymentAdminModel();
            model.Payment = payment;
            model.CurrentPageIndex = page;
            model.PageCount = maxPage;

            return View(model);
        }


        // GET: PaymentController/Details/5
        public IActionResult Details(int id)
        {
            List<Payment> payments = paymentDAL.getAll();
            Payment payment = payments.FirstOrDefault(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: PaymentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PaymentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PaymentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PaymentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PaymentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PaymentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
