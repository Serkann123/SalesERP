using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class OrderDetailController : BaseController
    {
        private readonly IOrderDetailService _orderDetailService;

        public OrderDetailController(IOrderDetailService orderDetailService)
        {
            _orderDetailService = orderDetailService;
        }

        [Authorize(Policy = AppPermissions.OrderDetail.Read)]
        public async Task<IActionResult> Index(GridifyRequest request)
        {
            var columnBuilder = new FilterColumnBuilder<OrderDetail>()
                .Add(x => x.Order.Customer.Name, "Müşteri")
                .Add(x => x.Product.Name, "Ürün")
                .Add(x => x.Quantity, "Miktar");

            request = columnBuilder.BuildGridifyRequest(request, "OrderDetailId desc");
            var pagedList = await _orderDetailService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            SetTableHeader(
                "Sipariş Detayları",
                string.Empty,
                pagedList.TotalItemCount,
                columnBuilder.Columns);

            return await ViewOrPartialAsync("_OrderDetailTable", pagedList);
        }
    }
}
