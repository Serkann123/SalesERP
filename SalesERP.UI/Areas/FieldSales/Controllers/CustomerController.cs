using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using SalesERP.UI.Builders.Filtering;
using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Extensions;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Filters;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    [Area("FieldSales")]
    [Authorize(Policy = AppPermissions.FieldSales.Access)]
    public class CustomerController : FieldSalesBaseController
    {
        private readonly ICustomerService _customerService;
        private readonly ILocationProvider _locationProvider;

        public CustomerController(
            ICustomerService customerService,
            ILocationProvider locationProvider)
        {
            _customerService = customerService;
            _locationProvider = locationProvider;
        }

        public async Task<IActionResult> Index(
            GridifyRequest request,
            string? city,
            string? district)
        {
            request.PageSize = 12;

            var columnBuilder = new FilterColumnBuilder<Customer>()
                .Add(x => x.Name, "Müşteri Adı");

            var cityFilter = string.IsNullOrWhiteSpace(city)
                ? string.Empty : $"City={city}";

            var districtFilter = string.IsNullOrWhiteSpace(district)
                ? string.Empty : $"District={district}";

            columnBuilder.BuildGridifyRequest(
                request,
                defaultOrderBy: "Name",
                cityFilter,
                districtFilter);

            var pagedList = await _customerService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            ViewBag.City = city;
            ViewBag.District = district;

            return ViewOrPartial("_CustomerResultWrapper", pagedList);
        }

        [HttpGet]
        public IActionResult GetCities()
        {
            return Json(_locationProvider.GetCities());
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomTable(
            GridifyRequest request,
            string? city,
            string? district)
        {
            request.PageSize = 12;

            var columnBuilder = new FilterColumnBuilder<Customer>()
                .Add(x => x.Name, "Müşteri Adı");

            columnBuilder.BuildGridifyRequest(
                request,
                defaultOrderBy: "Name",
                string.IsNullOrWhiteSpace(city) ? "" : $"City={city}",
                string.IsNullOrWhiteSpace(district) ? "" : $"District={district}");

            var pagedList = await _customerService.GetAllAsync(request);

            ViewBag.CurrentRequest = request;
            ViewBag.City = city;
            ViewBag.District = district;

            return PartialView("_CustomerTablePartial", pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> AutocompleteSearch(string query)
        {
            return await HandleAutocompleteAsync<
                ResultCustomerDto,
                CustomerAutocompleteDataViewModel>(
                query,
                request => _customerService.GetAllAsync(request),
                item => new CustomerAutocompleteDataViewModel
                {
                    Phone = item.Phone,
                    City = item.City,
                    District = item.District
                },
                item => item.Name);
        }
    }
}