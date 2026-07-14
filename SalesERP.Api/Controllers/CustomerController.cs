using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : BaseCrudController<Customer, ResultCustomerDto,
    CreateCustomerDto, UpdateCustomerDto, GetCustomerDto>
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService, IMapper mapper)
            : base(customerService, mapper)
        {
            _customerService = customerService;
        }

        [Authorize(Policy = AppPermissions.Customer.Read)]
        public override Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            return base.GetFiltered(filterDto);
        }


        [Authorize(Policy = AppPermissions.Customer.Read)]
        public override Task<IActionResult> GetAll()
        {
            return base.GetAll();
        }


        [Authorize(Policy = AppPermissions.Customer.Read)]
        public override Task<IActionResult> GetById(int id)
        {
            return base.GetById(id);
        }


        [Authorize(Policy = AppPermissions.Customer.Create)]
        public override Task<IActionResult> Create(CreateCustomerDto createDto)
        {
            return base.Create(createDto);
        }


        [Authorize(Policy = AppPermissions.Customer.Update)]
        public override Task<IActionResult> Update(UpdateCustomerDto updateDto)
        {
            return base.Update(updateDto);
        }


        [Authorize(Policy = AppPermissions.Customer.Delete)]
        public override Task<IActionResult> Delete(int id)
        {
            return base.Delete(id);
        }


        [HttpGet("FieldSalesGetFiltered")]
        [Authorize(Policy = AppPermissions.Customer.Read)]
        public async Task<IActionResult> FieldSalesGetFiltered([FromQuery] FieldSalesCustomerFilterRequestDto filterDto)
        {
            var query = _customerService.TGetQueryable();

            if (!string.IsNullOrWhiteSpace(filterDto.City))
                query = query.Where(x => EF.Functions.ILike(x.City, $"%{filterDto.City}%"));

            if (!string.IsNullOrWhiteSpace(filterDto.District))
                query = query.Where(x => EF.Functions.ILike(x.District, $"%{filterDto.District}%"));

            return await GetFilteredResult(query, filterDto, x => x.CustomerId);
        }
    }
}