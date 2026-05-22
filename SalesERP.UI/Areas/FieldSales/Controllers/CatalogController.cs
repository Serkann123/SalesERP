using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Interfaces;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = "AdminOrFieldSales")]
    public class CatalogController : Controller
    {
        private readonly IProductService _productService;

        public CatalogController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(string customerName)
        {
            ViewBag.CustomerName = string.IsNullOrEmpty(customerName) ? "Müşteri Seçilmedi" : customerName;

            var values = await _productService.ResultProductsWithCategoryAsync();
            return View(values);
        }
    }
}