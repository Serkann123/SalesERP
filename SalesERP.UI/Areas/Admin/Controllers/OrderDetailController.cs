using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.OrderDetailDto;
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
    public class OrderDetailController : BaseController
    {
        private readonly IOrderDetailService _orderDetailService;
        private readonly ILookupService _lookupService;

        public OrderDetailController(
            IOrderDetailService orderDetailService,
            ILookupService lookupService
            )
        {
            _orderDetailService = orderDetailService;
            _lookupService = lookupService;
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<OrderDetail>()
              .Add(x => x.Product.Name, "Ürün")
              .Add(x => x.Quantity, "Adet")
              .Add(x => x.TotalPrice, "Toplam Fiyat")
              .Add(x => x.UnitPrice, "Birim Fiyat");

            request = columnBuilder.BuildGridifyRequest(request, "OrderDetailId desc");

            var pagedList = await _orderDetailService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;

            SetTableHeader("Sipariþ Detaylarý", "Sipariþ Detayý Ekle", pagedList.TotalItemCount, columnBuilder.Columns);

            return await ViewOrPartialAsync("_OrderDetailTable", pagedList);
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Create)]
        [HttpGet]
        public async Task<IActionResult> CreateOrderDetail()
        {
            await LoadSelectListsAsync();
            SetCreateFormConfig(_createFormConfig);
            return View();
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Create)]
        [HttpPost]
        public async Task<IActionResult> CreateOrderDetail(CreateOrderDetailDto createOrderDetailDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetCreateFormConfig(_createFormConfig);
                return View(createOrderDetailDto);
            }

            var (result, response) = await _orderDetailService.CreateAsync(createOrderDetailDto);

            if (result)
            {
                this.AddToast("Sipariþ detayý baþarýyla eklendi", ToastType.Success);
                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Sipariþ detayý eklenirken bir hata oluþtu!");
            SetCreateFormConfig(_createFormConfig);
            return View(createOrderDetailDto);
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Delete)]
        [HttpPost]
        public async Task<IActionResult> DeleteOrderDetail([FromHashids] int id, string? returnUrl)
        {
            var result = await _orderDetailService.DeleteAsync(id);

            this.AddToast(result ? "Sipariþ detayý silme iþlemi baþarýlý" : "Sipariþ detayý silinemedi!",
                result ? ToastType.Success : ToastType.Error);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Update)]
        [HttpGet]
        public async Task<IActionResult> UpdateOrderDetail([FromHashids] int id, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            var value = await _orderDetailService.GetByIdAsync(id);

            if (value == null)
                return RedirectToAction(nameof(Index));

            await LoadSelectListsAsync();
            SetUpdateFormConfig(UpdateFormConfig(value.OrderDetailId));
            return View(value);
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Update)]
        [HttpPost]
        public async Task<IActionResult> UpdateOrderDetail(UpdateOrderDetailDto updateOrderDetailDto, string? returnUrl)
        {
            ViewData["ReturnUrl"] = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                SetUpdateFormConfig(UpdateFormConfig(updateOrderDetailDto.OrderDetailId));
                return View(updateOrderDetailDto);
            }

            var (result, response) = await _orderDetailService.UpdateAsync(updateOrderDetailDto);

            if (result)
            {
                this.AddToast("Sipariþ detayý güncellendi.", ToastType.Success);
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return LocalRedirect(returnUrl);

                return RedirectToAction(nameof(Index));
            }

            await LoadSelectListsAsync();
            await ApplyApiErrorsAsync(response, "Güncelleme sýrasýnda bir hata meydana geldi.");
            SetUpdateFormConfig(UpdateFormConfig(updateOrderDetailDto.OrderDetailId));
            return View(updateOrderDetailDto);
        }

        private async Task LoadSelectListsAsync()
        {
            var orders = await _lookupService.GetOrderDetailOrdersAsync();

            ViewBag.Orders = orders.ToSelectList(
                x => x.Value,
                x => x.Text);

            var products = await _lookupService.GetOrderDetailProductsAsync();

            ViewBag.Products = products.ToSelectList(
                x => x.Value,
                x => x.Text);
        }

        private static readonly CreateFormConfigViewModel _createFormConfig = new()
        {
            Title = "Sipariþ Detayý Ekle",
            Subtitle = "Sipariþ detayý bilgilerini girerek yeni kayýt oluþturabilirsiniz."
        };

        private static UpdateFormConfigViewModel UpdateFormConfig(int entityId) => new()
        {
            Title = "Sipariþ Detayý Düzenle",
            Subtitle = "Sipariþ detayý bilgilerini güncelleyebilirsiniz.",
            HashedId = entityId,
            IdPropertyName = "OrderDetailId"
        };
    }
}
