using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Filters;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = "AdminOrFieldSales")]
    public class CustomerController : FieldSalesBaseController
    {
        private readonly ICustomerService _customerService;
        private readonly ILocationProvider _locationProvider;

        public CustomerController(ICustomerService customerService, ILocationProvider locationProvider)
        {
            _customerService = customerService;
            _locationProvider = locationProvider;
        }

        public async Task<IActionResult> Index(FieldSalesCustomerFilterRequestDto req)
        {
            req.SearchFields = new List<string> { "Name" };

            req.PageSize = 12;

            var pagedList = await _customerService.FieldSalesGetFiltered(req);
            ViewBag.CurrentRequest = req;

            return ViewOrPartial("_CustomerResultWrapper", pagedList);
        }

        [HttpGet]
        public IActionResult GetCities()
        {
            var cities = _locationProvider.GetCities();
            return Json(cities);
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomTable(FieldSalesCustomerFilterRequestDto req)
        {
            req.PageSize = 12;

            var pagedList = await _customerService.FieldSalesGetFiltered(req);
            ViewBag.CurrentRequest = req;

            return PartialView("_CustomerTablePartial", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> AutocompleteSearch(string query)
        {
            return await HandleAutocompleteAsync<FieldSalesCustomerFilterRequestDto, ResultCustomerDto, CustomerAutocompleteDataViewModel>(
                query,
                getFilteredDataFunc: async (req) => await _customerService.FieldSalesGetFiltered(req),
                mapValueFunc: (item) => item.Name,
                mapDataFunc: (item) => new CustomerAutocompleteDataViewModel
                {
                    Phone = item.Phone,
                    City = item.City,
                    District = item.District
                }
            );
        }
    }
}
