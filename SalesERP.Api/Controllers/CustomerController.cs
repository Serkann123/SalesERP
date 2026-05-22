using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.FilterDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly SalesERPContext _context;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerService customerService, IMapper mapper, SalesERPContext context)
        {
            _customerService = customerService;
            _mapper = mapper;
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

        [HttpGet("Filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] FieldSalesFilterRequestDto filterDto)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterDto.City))
                query = query.Where(x => EF.Functions.ILike(x.City, $"%{filterDto.City}%"));

            if (!string.IsNullOrWhiteSpace(filterDto.District))
                query = query.Where(x => EF.Functions.ILike(x.District, $"%{filterDto.District}%"));

            var sortedQuery = query.OrderBy(x => x.CustomerId);

            var result = await FilterHelper.GetFilteredPagedAsync<Customer, ResultCustomerDto>(
                sortedQuery, filterDto, _mapper);

            if (result.Data == null || !result.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            return Ok(result);
        }
    }
}