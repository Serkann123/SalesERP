using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Areas.Admin.Controllers;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Filters;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = "AdminOrFieldSales")]
    public class CatalogController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CatalogController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(FieldSalesCatalogFilterRequestDto req, string customerName)
        {
            ViewBag.CustomerName = string.IsNullOrEmpty(customerName) ? "Müşteri Seçilmedi" : customerName;

            req.SearchFields = new List<string> { "Name" };

            req.PageSize = 16;

            var pagedList = await _productService.FieldSalesCatalogGetFiltered(req);
           
            ViewBag.CurrentRequest = req;

            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.ToSelectList(x => x.CategoryId, x => x.Name);

            return View(pagedList);
        }
    }
}