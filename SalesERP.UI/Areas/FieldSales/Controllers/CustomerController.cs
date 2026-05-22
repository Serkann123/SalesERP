using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Interfaces;
using SalesERP.UI.ViewModel;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = "AdminOrFieldSales")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(FieldSalesFilterRequestDto req)
        {
            req.SearchFields = new List<string> { "Name" };

            req.PageSize = 12;

            var pagedList = await _customerService.GetFilteredAsync(req);
            ViewBag.CurrentRequest = req;

            return View(pagedList);
        }
    }
}
