using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerService customerService, IMapper mapper)
        {
            _customerService = customerService;
            _mapper = mapper;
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
            return Ok("Müþteri baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto)
        {
            await _customerService.TUpdateAsync(_mapper.Map<Customer>(updateCustomerDto));
            return Ok("Müþteri baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var entity = await _customerService.TGetByIdAsync(id);
            await _customerService.TDeleteAsync(entity);
            return Ok("Müþteri baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var value = await _customerService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetCustomerDto>(value));
        }
    }
}
