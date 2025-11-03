using Microsoft.AspNetCore.Mvc;
using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Models;

namespace BaiTapLonWeb.ViewComponents
{
    public class MenuCategoryViewComponent: ViewComponent
    {
        CategoryDAL categoryDAL = new CategoryDAL();
        public IViewComponentResult Invoke()
        {
            List<CategoryMenu> categoryMenus = new List<CategoryMenu>();
            categoryMenus = categoryDAL.getAllWithCount();
            return View("Default", categoryMenus);
        }
    }
}
