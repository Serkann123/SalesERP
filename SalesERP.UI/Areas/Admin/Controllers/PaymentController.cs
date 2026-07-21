using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.PaymentDto;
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
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly ILookupService _lookupService;

        public PaymentController(IPaymentService paymentService, ILookupService lookupService)
        {
            _paymentService = paymentService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.Payment.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Payment>()
                .Add(x => x.PaymentType, "Ödeme Türü")
                .Add(x => x.Amount, "Tutar")
                .Add(x => x.Description, "Açıklama");

            request = columnBuilder.BuildGridifyRequest(request, "PaymentDate desc");

            var pagedList = await _paymentService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Ödeme Listesi", "Ödeme Ekle", pagedList.TotalItemCount, columnBuilder.Columns);
            return await ViewOrPartialAsync("_PaymentTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Payment.Create)]
        [HttpGet]
        public async Task<IActionResult> CreatePayment()
        {
            await LoadInvoicesAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Payment.Create)]
        [HttpPost]
        public async Task<IActionResult> CreatePayment(CreatePaymentDto createPaymentDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoicesAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createPaymentDto);
            }

            var (result, response) = await _paymentService.CreateAsync(createPaymentDto);

            if (result)
            {
                this.AddToast("Ödeme başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadInvoicesAsync();
            await ApplyApiErrorsAsync(response, "Ödeme eklenirken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createPaymentDto);
        }

        [Authorize(Policy = AppPermissions.Payment.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeletePayment([FromHashids] int id, string? returnUrl)
        {
            var result = await _paymentService.DeleteAsync(id);

            this.AddToast(result ? "Ödeme silme işlemi başarılı" : _paymentService.LastErrorMessage ?? "Ödeme silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Payment.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdatePayment([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _paymentService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadInvoicesAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.PaymentId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Payment.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdatePayment(UpdatePaymentDto updatePaymentDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                await LoadInvoicesAsync();
                SetUpdateFormConfig(UpdateFormConfig(updatePaymentDto.PaymentId));
                return View(updatePaymentDto);
            }

            var (result, response) = await _paymentService.UpdateAsync(updatePaymentDto);

            if (result)
            {
                this.AddToast("Ödeme güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadInvoicesAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updatePaymentDto.PaymentId));
            return View(updatePaymentDto);
        }

        private async Task LoadInvoicesAsync()
        {
            var invoices = await _lookupService.GetPaymentInvoicesAsync();

            ViewBag.Invoices = invoices.ToSelectList(
                x => x.Value,
                x => x.Text);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Ödeme Ekle",
            Subtitle = "Ödeme bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Ödeme Düzenle",
            Subtitle = "Ödeme bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "PaymentId"
        };
    }
}
