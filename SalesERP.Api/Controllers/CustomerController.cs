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
    public class CustomerController : BaseFilterController<Customer, ResultCustomerDto>
    {
        private readonly ICustomerService _customerService;
        private readonly SalesERPContext _context;

        public CustomerController(ICustomerService customerService, IMapper mapper, SalesERPContext context)
            :base(customerService, mapper)
        {
            _customerService = customerService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> CustomerGet()
        {
            var values = await _customerService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultCustomerDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            await _customerService.TCreateAsync(_mapper.Map<Customer>(createCustomerDto));
            return Ok("M��teri ba�ar�yla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto)
        {
            await _customerService.TUpdateAsync(_mapper.Map<Customer>(updateCustomerDto));
            return Ok("M��teri ba�ar�yla g�ncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var entity = await _customerService.TGetByIdAsync(id);
            await _customerService.TDeleteAsync(entity);
            return Ok("M��teri ba�ar�yla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var value = await _customerService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetCustomerDto>(value));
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