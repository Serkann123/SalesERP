using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Forms;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CustomerController : BaseController
    {
        private readonly ICustomerService _customerService;
        private readonly ILocationProvider _locationProvider;

        public CustomerController(ICustomerService customerService, ILocationProvider locationProvider)
        {
            _customerService = customerService;
            _locationProvider = locationProvider;
        }

        [Authorize(Policy = AppPermissions.Customer.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Customer>()
                .Add(x => x.Name, "Müşteri Adı")
                .Add(x => x.City, "Şehir");

            request = columnBuilder.BuildGridifyRequest(request, "Name");

            var pagedList = await _customerService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Müşteri Listesi", "Müşteri Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_CustomerTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.Customer.Create)]
        [HttpGet]
        public IActionResult CreateCustomer()
        {
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.Customer.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            if (!ModelState.IsValid)
            {
                SetCreateFormConfig(_createFormConfig);
                return View(createCustomerDto);
            }

            var (result, response) = await _customerService.CreateAsync(createCustomerDto);

            if (result)
            {
                this.AddToast("Müşteri başarıyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await ApplyApiErrorsAsync(response, "Müşteri eklenirken bir hata oluştu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createCustomerDto);
        }

        [Authorize(Policy = AppPermissions.Customer.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteCustomer([FromHashids] int id, string? returnUrl)
        {
            var result = await _customerService.DeleteAsync(id);

            this.AddToast(result ? "Müşteri silme işlemi başarılı" : _customerService.LastErrorMessage ?? "Müşteri silinemedi!",
               result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.Customer.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateCustomer([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _customerService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            SetUpdateFormConfig(UpdateFormConfig(value.CustomerId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.Customer.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                SetUpdateFormConfig(UpdateFormConfig(updateCustomerDto.CustomerId));
                return View(updateCustomerDto);
            }

            var (result, response) = await _customerService.UpdateAsync(updateCustomerDto);

            if (result)
            {
                this.AddToast("Müşteri bilgileri güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await ApplyApiErrorsAsync(response, "Güncelleme sırasında bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateCustomerDto.CustomerId));
            return View(updateCustomerDto);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Müşteri Ekle",
            Subtitle = "Müşteri bilgilerini girerek yeni kayıt oluşturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Müşteri Düzenle",
            Subtitle = "Müşteri bilgilerini güncelleyerek kayıtları modernize edebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "CustomerId"
        };

        [HttpGet]
        public IActionResult GetCities()
        {
            var cities = _locationProvider.GetCities();
            return Json(cities);
        }
    }
}
