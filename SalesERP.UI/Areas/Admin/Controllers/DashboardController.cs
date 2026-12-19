using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IInvoiceService _invoiceService;

        public DashboardController(
            IOrderService orderService,
            IProductService productService,
            ICustomerService customerService,
            IInvoiceService invoiceService)
        {
            _orderService = orderService;
            _productService = productService;
            _customerService = customerService;
            _invoiceService = invoiceService;
        }

        public async Task<IActionResult> Index()
        {
            var ordersTask = SafeFetchAsync(() => _orderService.GetAllAsync(new GridifyRequest
            {
                Page = 1,
                PageSize = 5,
                OrderBy = "OrderDate desc"
            }));

            var productsTask = SafeFetchAsync(() => _productService.GetAllAsync(new GridifyRequest
            {
                Page = 1,
                PageSize = 5,
                OrderBy = "StockQuantity asc"
            }));

            var customersTask = SafeFetchAsync(() => _customerService.GetAllAsync(new GridifyRequest
            {
                Page = 1,
                PageSize = 1
            }));

            var invoicesTask = SafeFetchAsync(() => _invoiceService.GetAllAsync(new GridifyRequest
            {
                Page = 1,
                PageSize = 1
            }));

            await Task.WhenAll(ordersTask, productsTask, customersTask, invoicesTask);

            var orders = await ordersTask;
            var products = await productsTask;
            var customers = await customersTask;
            var invoices = await invoicesTask;

            var model = new AdminDashboardViewModel
            {
                TotalOrders = orders?.TotalItemCount ?? 0,
                TotalProducts = products?.TotalItemCount ?? 0,
                TotalCustomers = customers?.TotalItemCount ?? 0,
                TotalInvoices = invoices?.TotalItemCount ?? 0,
                RecentOrders = orders?.ToList() ?? [],
                LowStockProducts = products?.ToList() ?? []
            };

            return View(model);
        }

        private static async Task<T?> SafeFetchAsync<T>(Func<Task<T>> action) where T : class
        {
            try
            {
                return await action();
            }
            catch
            {
                return null;
            }
        }
    }
}
