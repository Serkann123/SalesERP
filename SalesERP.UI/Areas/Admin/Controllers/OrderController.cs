using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize(Policy = AppPermissions.Order.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<Order>()
                .Add(x => x.Customer.Name, "Müşteri")
                .Add(x => x.OrderStatus, "Sipariş Durumu")
                .Add(x => x.TotalAmount, "Toplam Tutar");

            request = columnBuilder.BuildGridifyRequest(request, "OrderDate desc");
            var pagedList = await _orderService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            SetTableHeader(
                "Sipariş Listesi",
                string.Empty,
                pagedList.TotalItemCount,
                columnBuilder.Columns);

            return await ViewOrPartialAsync("_OrderTable", pagedList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> ConfirmOrder([FromHashids] int id, string? returnUrl)
        {
            var (ok, message) = await _orderService.ConfirmAsync(id);
            this.AddToast(message, ok ? ToastType.Success : ToastType.Error);
            return RedirectBack(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> CancelOrder([FromHashids] int id, string? returnUrl)
        {
            var (ok, message) = await _orderService.CancelAsync(id);
            this.AddToast(message, ok ? ToastType.Success : ToastType.Error);
            return RedirectBack(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> ShipOrder([FromHashids] int id, string? returnUrl)
        {
            var (ok, message) = await _orderService.ShipAsync(id);
            this.AddToast(message, ok ? ToastType.Success : ToastType.Error);
            return RedirectBack(returnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPermissions.Order.Update)]
        public async Task<IActionResult> DeliverOrder([FromHashids] int id, string? returnUrl)
        {
            var (ok, message) = await _orderService.DeliverAsync(id);
            this.AddToast(message, ok ? ToastType.Success : ToastType.Error);
            return RedirectBack(returnUrl);
        }

        private IActionResult RedirectBack(string? returnUrl)
        {
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
        }
    }
}
