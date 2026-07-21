using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.InvoiceDto;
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
    public class InvoiceController : BaseController
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IOrderService _orderService;
        private readonly ILookupService _lookupService;

        public InvoiceController(IInvoiceService invoiceService, IOrderService orderService,
           ILookupService lookupService)
        {
            _invoiceService = invoiceService;
            _orderService = orderService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.Invoice.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Invoice>()
            .Add(x => x.InvoiceNumber, "Fatura No")
            .Add(x => x.Order.Customer.Name, "Müşteri Adı")
            .Add(x => x.Order.User.UserName, "Oluşturan Kullanıcı")
            .Add(x => x.InvoiceStatus, "Fatura Durumu")
            .Add(x => x.TotalAmount, "Toplam Tutar");

            request = columnBuilder.BuildGridifyRequest(request, "Date desc");

            var pagedList = await _invoiceService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            // 2. Metodumuza gönderiyoruz
            SetTableHeader("Fatura Listesi", "Fatura Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_InvoiceTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Invoice.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateInvoice()
        {
            await LoadOrdersAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Invoice.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateInvoice(CreateInvoiceDto createInvoiceDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadOrdersAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createInvoiceDto);
            }

            var (result, response) = await _invoiceService.CreateAsync(createInvoiceDto);

            if (result)
            {
                this.AddToast("Fatura başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadOrdersAsync();
            await ApplyApiErrorsAsync(response, "Fatura eklenirken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createInvoiceDto);
        }

        [Authorize(Policy = AppPermissions.Invoice.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteInvoice([FromHashids] int id, string? returnUrl)
        {
            var result = await _invoiceService.DeleteAsync(id);

            this.AddToast(result ? "Fatura silme işlemi başarılı" : _invoiceService.LastErrorMessage ?? "Fatura silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Invoice.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateInvoice([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _invoiceService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadOrdersAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.InvoiceId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Invoice.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateInvoice(UpdateInvoiceDto updateInvoiceDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                await LoadOrdersAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateInvoiceDto.InvoiceId));
                return View(updateInvoiceDto);
            }

            var (result, response) = await _invoiceService.UpdateAsync(updateInvoiceDto);

            if (result)
            {
                this.AddToast("Fatura güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadOrdersAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateInvoiceDto.InvoiceId));
            return View(updateInvoiceDto);
        }

        private async Task LoadOrdersAsync()
        {
            var orders = await _lookupService.GetInvoiceOrdersAsync();

            ViewBag.Orders = orders.ToSelectList(
                x => x.Value,
                x => x.Text);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Fatura Ekle",
            Subtitle = "Fatura bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Fatura Düzenle",
            Subtitle = "Fatura bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "InvoiceId"
        };
    }
}
