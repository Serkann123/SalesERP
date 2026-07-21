using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.InstallmentDto;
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
    public class InstallmentController : BaseController
    {
        private readonly IInstallmentService _installmentService;
        private readonly ILookupService _lookupService;

        public InstallmentController(IInstallmentService installmentService,
            ILookupService lookupService
            )
        {
            _installmentService = installmentService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.Installment.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Installment>()
                .Add(x => x.InstallmentNumber, "Taksit No")
                .Add(x => x.Amount, "Tutar")
                .Add(x => x.DueDate, "Vade Tarihi");

            request = columnBuilder.BuildGridifyRequest(request, "DueDate desc");

            var pagedList = await _installmentService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Taksit Listesi", "Taksit Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_InstallmentTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Installment.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateInstallment()
        {
            await LoadInvoicesAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Installment.Create)]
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

        [Authorize(Policy = AppPermissions.Installment.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteInstallment([FromHashids] int id, string? returnUrl)
        {
            var result = await _installmentService.DeleteAsync(id);

            this.AddToast(result ? "Taksit silme işlemi başarılı" : _installmentService.LastErrorMessage ?? "Taksit silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Installment.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateInstallment([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _installmentService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadInvoicesAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.InstallmentId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Installment.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateInstallment(UpdateInstallmentDto updateInstallmentDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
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
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadInvoicesAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateInstallmentDto.InstallmentId));
            return View(updateInstallmentDto);
        }

        private async Task LoadInvoicesAsync()
        {
            var invoices = await _lookupService.GetInstallmentInvoicesAsync();

            ViewBag.Invoices = invoices.ToSelectList(
                x => x.Value,
                x => x.Text);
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
