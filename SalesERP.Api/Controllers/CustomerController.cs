using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : BaseCrudController<Customer, ResultCustomerDto,
    CreateCustomerDto, UpdateCustomerDto, GetCustomerDto>
    {
        private readonly SalesERPContext _context;

        public CustomerController(ICustomerService customerService, IMapper mapper,
            SalesERPContext context)
            : base(customerService, mapper)
        {
            _context = context;
        }

        [HttpGet("FieldSalesGetFiltered")]
        public async Task<IActionResult> FieldSalesGetFiltered([FromQuery] FieldSalesCustomerFilterRequestDto filterDto)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterDto.City))
                query = query.Where(x => EF.Functions.ILike(x.City, $"%{filterDto.City}%"));

            if (!string.IsNullOrWhiteSpace(filterDto.District))
                query = query.Where(x => EF.Functions.ILike(x.District, $"%{filterDto.District}%"));

            return await GetFilteredResult(query, filterDto, x => x.CustomerId);
        }
    }
}