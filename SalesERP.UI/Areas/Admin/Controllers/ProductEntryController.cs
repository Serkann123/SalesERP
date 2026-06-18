using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using SalesERP.UI.ViewModel.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProductEntryController : BaseController
    {
        private readonly IProductEntryService _productEntryService;
        private readonly IProductService _productService;

        public ProductEntryController(IProductEntryService productEntryService, IProductService productService)
        {
            _productEntryService = productEntryService;
            _productService = productService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _productEntryService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Stok Kabul Listesi", "Stok Kabul Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel { PropertyName = "ProductName", DisplayName = "Ürün" },
                new FilterColumnViewModel { PropertyName = "SupplierName", DisplayName = "Tedarikçi" },
                new FilterColumnViewModel { PropertyName = "Quantity", DisplayName = "Miktar" }
            });

            return ViewOrPartial("_ProductEntryTable", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateProductEntry()
        {
            await LoadProductsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductEntry(CreateProductEntryDto createProductEntryDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createProductEntryDto);
            }

            var (result, response) = await _productEntryService.CreateAsync(createProductEntryDto);

            if (result)
            {
                this.AddToast("Stok kabul baþarýyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Stok kabul eklenirken bir hata oluþtu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createProductEntryDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProductEntry([FromHashids] int id)
        {
            var result = await _productEntryService.DeleteAsync(id);

            this.AddToast(result ? "Stok kabul silme iþlemi baþarýlý" : "Stok kabul silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProductEntry([FromHashids] int id)
        {
            var value = await _productEntryService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadProductsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.ProductEntryId));
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProductEntry(UpdateProductEntryDto updateProductEntryDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateProductEntryDto.ProductEntryId));
                return View(updateProductEntryDto);
            }

            var (result, response) = await _productEntryService.UpdateAsync(updateProductEntryDto);

            if (result)
            {
                this.AddToast("Stok kabul güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sýrasýnda bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateProductEntryDto.ProductEntryId));
            return View(updateProductEntryDto);
        }

        private async Task LoadProductsAsync()
        {
            var products = await _productService.GetAllAsync();
            ViewBag.Products = products.ToSelectList(x => x.ProductId, x => x.Name);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Stok Kabul Ekle",
            Subtitle = "Stok kabul bilgilerini girerek yeni kayýt oluþturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Stok Kabul Düzenle",
            Subtitle = "Stok kabul bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "ProductEntryId"
        };
    }
}
