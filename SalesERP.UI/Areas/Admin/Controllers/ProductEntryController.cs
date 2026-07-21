using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ProductEntryController : BaseController
    {
        private readonly IProductEntryService _productEntryService;
        private readonly ILookupService _lookupService;

        public ProductEntryController(IProductEntryService productEntryService,
            ILookupService lookupService
            )
        {
            _productEntryService = productEntryService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<ProductEntry>()
                .Add(x => x.Product.Name, "Ürün")
                .Add(x => x.SupplierName, "Tedarikçi")
                .Add(x => x.Quantity, "Miktar");

            request = columnBuilder.BuildGridifyRequest(request, "EntryDate desc");

            var pagedList = await _productEntryService.GetAllAsync(request);
            ViewBag.CurrentRequest = request;

            SetTableHeader("Stok Kabul Listesi", "Stok Kabul Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_ProductEntryTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateProductEntry()
        {
            await LoadProductsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Create)]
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
                this.AddToast("Stok kabul başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Stok kabul eklenirken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createProductEntryDto);
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteProductEntry([FromHashids] int id, string? returnUrl)
        {
            var result = await _productEntryService.DeleteAsync(id);

            this.AddToast(result ? "Stok kabul silme işlemi başarılı" : _productEntryService.LastErrorMessage ?? "Stok kabul silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateProductEntry([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _productEntryService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadProductsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.ProductEntryId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.ProductEntry.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateProductEntry(UpdateProductEntryDto updateProductEntryDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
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
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateProductEntryDto.ProductEntryId));
            return View(updateProductEntryDto);
        }

        private async Task LoadProductsAsync()
        {
            var products = await _lookupService.GetProductEntryProductsAsync();

            ViewBag.Products = products.ToSelectList(
                x => x.Value,
                x => x.Text);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Stok Kabul Ekle",
            Subtitle = "Stok kabul bilgilerini girerek yeni kayıt oluşturabilirsiniz."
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
