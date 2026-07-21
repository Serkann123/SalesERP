using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Areas.FieldSales.ViewCompoents
    .CatalogViewComponents
{
    [NonViewComponent]
    public class CatalogDetailModalViewComponent :
        ViewComponent
    {
        private readonly IProductService _productService;

        public CatalogDetailModalViewComponent(
            IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int productId)
        {
            var value = await _productService.GetDetailAsync(productId);

            if (value is null)
                return Content("Ürün bulunamadı.");

            return View(value);
        }
    }
}
