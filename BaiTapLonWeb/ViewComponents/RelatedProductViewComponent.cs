using Microsoft.AspNetCore.Mvc;
using BaiTapLonWeb.DAL;
using BaiTapLonWeb.Models;

namespace BaiTapLonWeb.ViewComponents
{
	public class RelatedProductViewComponent: ViewComponent
	{
        private readonly ProductDAL _productDAL;

        // Constructor injection for ProductDAL
        public RelatedProductViewComponent(ProductDAL productDAL)
        {
            _productDAL = productDAL;
        }

        // Invoke method for getting related products
        public IViewComponentResult Invoke(int categoryId, int currentProductId, int? limit)
        {
            // Default limit to 4 if not specified
            int limitPro = limit ?? 4;

            // Fetch related products from ProductDAL
            var relatedProducts = _productDAL.GetRelatedProducts(categoryId, currentProductId, limitPro);

            // Return the view with the related products data
            return View(relatedProducts);
        }
    }
}
