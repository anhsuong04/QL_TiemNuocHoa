using Microsoft.AspNetCore.Mvc;
using BaiTapLonWeb.Helper;
using BaiTapLonWeb.Models;
using System.Diagnostics;

namespace BaiTapLonWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EMailService _emailService;
        public HomeController(ILogger<HomeController> logger, EMailService emailService)
        {
            _emailService = emailService;
            _logger = logger;
        }
        public IActionResult SendEmail()
        {
            _emailService.SendEmail("recipient@example.com", "Chủ đề email", "Nội dung email");
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [Route("/404")]
        public IActionResult PageNotfound()
        {
            return View();
        }
        [Route("/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
