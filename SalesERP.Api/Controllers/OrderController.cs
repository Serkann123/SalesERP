using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.OrderDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : BaseFilterController<Order, ResultOrderWithCustomerDto>
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService, IMapper mapper)
            : base(orderService, mapper)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> OrderGet()
        {
            var values = await _orderService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultOrderDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto createOrderDto)
        {
            await _orderService.TCreateAsync(_mapper.Map<Order>(createOrderDto));
            return Ok("Sipariþ baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrder(UpdateOrderDto updateOrderDto)
        {
            await _orderService.TUpdateAsync(_mapper.Map<Order>(updateOrderDto));
            return Ok("Sipariþ baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var entity = await _orderService.TGetByIdAsync(id);
            await _orderService.TDeleteAsync(entity);
            return Ok("Sipariþ baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var value = await _orderService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetOrderDto>(value));
        }

        protected override IQueryable<Order> GetQuery()
        {
            return _orderService.TGetQueryable(x => x.Customer);
        }
    }
}
