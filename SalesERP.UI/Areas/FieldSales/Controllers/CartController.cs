using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Dtos.InventoryDto;
using SalesERP.UI.Enums;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.FieldSales;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = AppPermissions.FieldSales.Access)]
    public class CartController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IOrderService _orderService;

        public CartController(ICustomerService customerService, IOrderService orderService)
        {
            _customerService = customerService;
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int customerId)
        {
            if (customerId <= 0)
            {
                return RedirectToAction("Index", "Customer", new { area = "FieldSales" });
            }

            var customer = await _customerService.GetByIdAsync(customerId);

            if (customer is null)
            {
                TempData["ErrorMessage"] = "Müşteri bulunamadı.";

                return RedirectToAction("Index", "Customer", new { area = "FieldSales" });
            }

            var model = new CartPageViewModel
            {
                Customer = new CartCustomerViewModel
                {
                    CustomerId = customer.CustomerId,
                    CustomerType = customer.CustomerType,

                    Name = customer.Name,
                    Phone = customer.Phone,
                    City = customer.City,
                    District = customer.District,
                    Address = customer.Address
                },

                DeliveryAddress = customer.Address
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = AppPermissions.Order.Create)]
        public async Task<IActionResult> Submit(
            [FromBody] CreateSalesOrderDto dto,
            CancellationToken cancellationToken)
        {
            var (ok, orderId, message) = await _orderService.SubmitAsync(
                dto,
                cancellationToken);

            if (!ok)
                return BadRequest(new { message });

            return Ok(new { orderId, message });
        }
    }
}
