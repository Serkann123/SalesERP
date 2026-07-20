using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Filters;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = AppPermissions.FieldSales.Access)]
    public class CatalogController : FieldSalesBaseController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CatalogController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(
            GridifyRequest request,
            int? categoryId,
            int? customerId,
            string? customerName)
        {
            request.PageSize = 16;

            var columnBuilder = new FilterColumnBuilder<Product>()
                .Add(x => x.Name, "Ürün Adı");

            var categoryFilter = categoryId.HasValue
                ? $"CategoryId={categoryId.Value}"
                : string.Empty;

            columnBuilder.BuildGridifyRequest(
                request,
                defaultOrderBy: "Name",
                categoryFilter);

            var pagedList = await _productService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            ViewBag.CategoryId = categoryId;
            ViewBag.CustomerId = customerId;
            ViewBag.CustomerName = string.IsNullOrWhiteSpace(customerName)
                ? "Müşteri Seçilmedi"
                : customerName;

            var categories = await _categoryService.GetAllAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "Name",
                categoryId);

            return ViewOrPartial("_CatalogResultWrapper", pagedList);
        }

        [HttpGet]
        public IActionResult DetailModal(int id)
        {
            return ViewComponent(
                "CatalogDetailModal",
                new { productId = id });
        }

        [HttpGet]
        public async Task<IActionResult> AutocompleteSearch(string query)
        {
            return await HandleAutocompleteAsync<
                ResultProductDto,
                CatalogAutocompleteDataViewModel>(
                query,
                request => _productService.GetAllAsync(request),
                item => new CatalogAutocompleteDataViewModel
                {
                    Price = item.Price
                },
                item => item.Name);
        }
    }
}