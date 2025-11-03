using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BaiTapLonWeb.Areas.admin.DAL;
using BaiTapLonWeb.Areas.admin.Models;
using BaiTapLonWeb.Helper;

namespace BaiTapLonWeb.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Administrator")]
    public class DashboardController : Controller
    {
        DashboardDAL dashboardDAL = new DashboardDAL();
        public IActionResult Index()
        {
            var model = new Dashboard
            {
                CategoryCount = dashboardDAL.GetCategoryCount(),
                SupplierCount = dashboardDAL.GetSupplierCount(),
                ProductCount = dashboardDAL.GetProductCount(),
                CustomerCount = dashboardDAL.GetCustomerCount(),
                TotalRevenue = dashboardDAL.GetTotalRevenue(),
                MonthlyRevenue = dashboardDAL.GetMonthlyRevenue(),
                MonthlyPayments = dashboardDAL.GetMonthlyPayments(),

            };
            return View(model);
        }
    }
}
