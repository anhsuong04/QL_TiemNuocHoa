using Microsoft.AspNetCore.Mvc;

namespace BaiTapLonWeb.Areas.admin.Controllers
{
    [Area("admin")]

    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
