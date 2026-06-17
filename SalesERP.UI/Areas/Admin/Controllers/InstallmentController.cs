using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.InstallmentDto;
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
    public class InstallmentController : BaseController
    {
        private readonly IInstallmentService _installmentService;
        private readonly IInvoiceService _invoiceService;

        public InstallmentController(IInstallmentService installmentService, IInvoiceService invoiceService)
        {
            _installmentService = installmentService;
            _invoiceService = invoiceService;
        }

        public async Task<IActionResult> Index(BaseFilterRequest req)
        {
            var pagedList = await _installmentService.GetFilteredAsync(req);

            ViewBag.CurrentRequest = req;

            SetTableHeader("Taksit Listesi", "Taksit Ekle", pagedList.Count, new List<FilterColumnViewModel>
            {
                new FilterColumnViewModel { PropertyName = "InstallmentNumber", DisplayName = "Taksit No" },
                new FilterColumnViewModel { PropertyName = "Amount", DisplayName = "Tutar" },
                new FilterColumnViewModel { PropertyName = "DueDate", DisplayName = "Vade Tarihi" }
            });

            return ViewOrPartial("_InstallmentTable", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> CreateInstallment()
        {
            await LoadInvoicesAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateInstallment(CreateInstallmentDto createInstallmentDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoicesAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createInstallmentDto);
            }

            var (result, response) = await _installmentService.CreateAsync(createInstallmentDto);

            if (result)
            {
                this.AddToast("Taksit başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadInvoicesAsync();
            await ApplyApiErrorsAsync(response, "Taksit eklenirken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createInstallmentDto);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteInstallment([FromHashids] int id)
        {
            var result = await _installmentService.DeleteAsync(id);

            this.AddToast(result ? "Taksit silme işlemi başarılı" : "Taksit silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateInstallment([FromHashids] int id)
        {
            var value = await _installmentService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadInvoicesAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.InstallmentId));
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateInstallment(UpdateInstallmentDto updateInstallmentDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoicesAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateInstallmentDto.InstallmentId));
                return View(updateInstallmentDto);
            }

            var (result, response) = await _installmentService.UpdateAsync(updateInstallmentDto);

            if (result)
            {
                this.AddToast("Taksit bilgileri güncellendi.", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadInvoicesAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateInstallmentDto.InstallmentId));
            return View(updateInstallmentDto);
        }

        private async Task LoadInvoicesAsync()
        {
            var invoices = await _invoiceService.GetAllAsync();
            ViewBag.Invoices = invoices.ToSelectList(x => x.InvoiceId, x => $"{x.InvoiceNumber} ({x.TotalAmount:N2} ₺)");
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Taksit Ekle",
            Subtitle = "Faturaya ait taksit ve vade bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Taksiti Düzenle",
            Subtitle = "Taksit tutar ve ödeme durumlarını güncelleyerek kayıtları modernize edebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "InstallmentId"
        };
    }
}