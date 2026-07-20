using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.StockMovementDto;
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
    public class StockMovementController : BaseController
    {
        private readonly IStockMovementService _stockMovementService;
        private readonly ILookupService _lookupService;

        public StockMovementController(IStockMovementService stockMovementService,
            ILookupService lookupService
            )
        {
            _stockMovementService = stockMovementService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.StockMovement.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<StockMovement>()
                .Add(x => x.Product.Name, "Ürün")
                .Add(x => x.MovementType, "Hareket Türü")
                .Add(x => x.Quantity, "Miktar");

            request = columnBuilder.BuildGridifyRequest(request, "Date desc");

            var pagedList = await _stockMovementService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Stok Hareketleri", "Stok Hareketi Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_StockMovementTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.StockMovement.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateStockMovement()
        {
            await LoadProductsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.StockMovement.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateStockMovement(CreateStockMovementDto createStockMovementDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createStockMovementDto);
            }

            var (result, response) = await _stockMovementService.CreateAsync(createStockMovementDto);

            if (result)
            {
                this.AddToast("Stok hareketi baþarýyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Stok hareketi eklenirken bir hata oluþtu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createStockMovementDto);
        }

        [Authorize(Policy = AppPermissions.StockMovement.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteStockMovement([FromHashids] int id, string? returnUrl)
        {
            var result = await _stockMovementService.DeleteAsync(id);

            this.AddToast(result ? "Stok hareketi silme iþlemi baþarýlý" : "Stok hareketi silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.StockMovement.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateStockMovement([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _stockMovementService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadProductsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.StockMovementId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.StockMovement.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateStockMovement(UpdateStockMovementDto updateStockMovementDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateStockMovementDto.StockMovementId));
                return View(updateStockMovementDto);
            }

            var (result, response) = await _stockMovementService.UpdateAsync(updateStockMovementDto);

            if (result)
            {
                this.AddToast("Stok hareketi güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadProductsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sýrasýnda bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateStockMovementDto.StockMovementId));
            return View(updateStockMovementDto);
        }

        private async Task LoadProductsAsync()
        {
            var products = await _lookupService.GetStockMovementProductsAsync();

            ViewBag.Products = products.ToSelectList(
                x => x.Value,
                x => x.Text);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Stok Hareketi Ekle",
            Subtitle = "Stok hareket bilgilerini girerek yeni kayýt oluþturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Stok Hareketi Düzenle",
            Subtitle = "Stok hareketi bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "StockMovementId"
        };
    }
}
