using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProductController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _productService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Ürün Listesi", "Ürün Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel{ PropertyName="Name",DisplayName="Ürün Adı"},
                new FilterColumnViewModel { PropertyName="Price", DisplayName="Fiyatı"},
                new FilterColumnViewModel { PropertyName="Description", DisplayName="Açıklama"}
            });

            return View(pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(createProductDto);
            }

            var (result, response) = await _productService.CreateAsync(createProductDto);

            if (result)
            {
                this.AddToast("Ürün başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();
            await ApplyApiErrorsAsync(response, "Ürün eklenirken bir hata oluştu!");
            return View(createProductDto);
        }

        [Authorize(Policy = "OnlyAdmin")]
        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteAsync(id);

            this.AddToast(result ? "Ürün silme işlemi başarılı" : "Ürün silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduct(int id)
        {
            var value = await _productService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadCategoriesAsync();
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View(updateProductDto);
            }

            var (result, response) = await _productService.UpdateAsync(updateProductDto);

            if (result)
            {
                this.AddToast("Ürün bilgileri güncellendi.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");

            return View(updateProductDto);
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = categories.ToSelectList(x => x.CategoryId, x => x.Name);
        }
    }
}
